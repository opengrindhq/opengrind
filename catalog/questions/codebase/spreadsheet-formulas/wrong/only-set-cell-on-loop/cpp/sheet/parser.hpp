// Builds a tree from a formula's tokens.
//
//     expression := term (("+" | "-") term)*
//     term       := factor (("*" | "/") factor)*
//     factor     := number | address | "-" factor | "(" expression ")" | function "(" argument ("," argument)* ")"
//     argument   := range | expression
#pragma once

#include <memory>
#include <stdexcept>
#include <string>
#include <unordered_set>
#include <variant>
#include <vector>

#include "addresses.hpp"
#include "tokens.hpp"
#include "values.hpp"

struct Expr;
using ExprPtr = std::shared_ptr<const Expr>;

struct NumberExpr { double value; };
struct ErrorExpr { std::string value; };
struct RefExpr { int column; int row; };
struct RangeExpr { Address first; Address last; };
struct NegateExpr { ExprPtr operand; };
struct BinaryExpr { char op; ExprPtr left; ExprPtr right; };
struct CallExpr { std::string function; std::vector<ExprPtr> args; };

// A formula's tree.
struct Expr {
    std::variant<NumberExpr, ErrorExpr, RefExpr, RangeExpr, NegateExpr, BinaryExpr, CallExpr> node;
};

// A formula that can't be read.
struct ParseError : std::runtime_error {
    using std::runtime_error::runtime_error;
};

namespace parser {

inline ExprPtr make(decltype(Expr::node) node) {
    return std::make_shared<const Expr>(Expr{std::move(node)});
}

// A tree for one cell's address, or #REF! when the address can't be in the sheet.
inline ExprPtr reference(const std::string& name) {
    auto where = addresses::parse(name);
    if (!where) return make(ErrorExpr{values::REF});
    return make(RefExpr{where->column, where->row});
}

class Reader {
public:
    explicit Reader(std::vector<Token> tokens) : tokens_(std::move(tokens)) {}

    const Token* peek() const { return at_ < tokens_.size() ? &tokens_[at_] : nullptr; }

    ExprPtr expression() {
        ExprPtr tree = term();
        while (atOperator("+-")) {
            char op = take().text[0];
            tree = make(BinaryExpr{op, tree, term()});
        }
        return tree;
    }

private:
    std::vector<Token> tokens_;
    std::size_t at_ = 0;

    const Token& take() {
        if (at_ >= tokens_.size()) throw ParseError("expected more");
        return tokens_[at_++];
    }

    const Token& take(Token::Kind kind) {
        if (at_ >= tokens_.size() || tokens_[at_].kind != kind) throw ParseError("expected a different token");
        return tokens_[at_++];
    }

    bool atOperator(const std::string& ops) const {
        const Token* token = peek();
        return token != nullptr && token->kind == Token::Kind::Operator && ops.find(token->text) != std::string::npos;
    }

    ExprPtr term() {
        ExprPtr tree = factor();
        while (atOperator("*/")) {
            char op = take().text[0];
            tree = make(BinaryExpr{op, tree, factor()});
        }
        return tree;
    }

    ExprPtr factor() {
        const Token& token = take();
        switch (token.kind) {
            case Token::Kind::Number: {
                auto number = values::parseNumber(token.text);
                if (!number) throw ParseError("bad number '" + token.text + "'");
                return make(NumberExpr{*number});
            }
            case Token::Kind::Operator:
                if (token.text == "-") return make(NegateExpr{factor()});
                break;
            case Token::Kind::Open: {
                ExprPtr tree = expression();
                take(Token::Kind::Close);
                return tree;
            }
            case Token::Kind::Name: {
                const Token* next = peek();
                if (next != nullptr && next->kind == Token::Kind::Open) return call(token.text);
                return reference(token.text);
            }
            default:
                break;
        }
        throw ParseError("unexpected '" + token.text + "'");
    }

    ExprPtr call(const std::string& function) {
        if (function != "SUM" && function != "MIN" && function != "MAX") throw ParseError("unknown function " + function);
        take(Token::Kind::Open);
        std::vector<ExprPtr> args{argument()};
        while (peek() != nullptr && peek()->kind == Token::Kind::Comma) {
            take();
            args.push_back(argument());
        }
        take(Token::Kind::Close);
        return make(CallExpr{function, std::move(args)});
    }

    ExprPtr argument() {
        const Token* token = peek();
        if (token != nullptr && token->kind == Token::Kind::Range) {
            take();
            std::size_t colon = token->text.find(':');
            auto first = addresses::parse(token->text.substr(0, colon));
            auto last = addresses::parse(token->text.substr(colon + 1));
            if (!first || !last) return make(ErrorExpr{values::REF});
            return make(RangeExpr{*first, *last});
        }
        return expression();
    }
};

// The tree of a formula's text, written without its leading =.
inline ExprPtr parse(const std::string& text) {
    std::vector<Token> list;
    try {
        list = tokens::tokenize(text);
    } catch (const TokenError& e) {
        throw ParseError(e.what());
    }
    Reader reader(std::move(list));
    ExprPtr tree = reader.expression();
    if (reader.peek() != nullptr) throw ParseError("unexpected '" + reader.peek()->text + "'");
    return tree;
}

// The names of every cell a tree reads, ranges included. A stack, not recursion, so any formula fits.
inline std::unordered_set<std::string> cellsRead(const Expr& tree) {
    std::unordered_set<std::string> names;
    std::vector<const Expr*> stack{&tree};
    while (!stack.empty()) {
        const Expr* node = stack.back();
        stack.pop_back();
        if (auto* ref = std::get_if<RefExpr>(&node->node)) {
            names.insert(addresses::name(ref->column, ref->row));
        } else if (auto* range = std::get_if<RangeExpr>(&node->node)) {
            for (auto& name : addresses::cellsBetween(range->first, range->last)) names.insert(std::move(name));
        } else if (auto* negate = std::get_if<NegateExpr>(&node->node)) {
            stack.push_back(negate->operand.get());
        } else if (auto* binary = std::get_if<BinaryExpr>(&node->node)) {
            stack.push_back(binary->left.get());
            stack.push_back(binary->right.get());
        } else if (auto* call = std::get_if<CallExpr>(&node->node)) {
            for (const ExprPtr& arg : call->args) stack.push_back(arg.get());
        }
    }
    return names;
}

}  // namespace parser
