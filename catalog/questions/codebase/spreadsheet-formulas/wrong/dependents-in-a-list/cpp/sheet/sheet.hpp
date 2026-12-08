// The sheet: what was typed into each cell, and what each cell shows.
//
// A change works out only the cell that changed and the cells that read it, directly or through other cells,
// each once and after everything it reads. Nothing here recurses, so a chain of any length fits.
#pragma once

#include <set>
#include <string>
#include <unordered_map>
#include <unordered_set>
#include <utility>
#include <vector>

#include "addresses.hpp"
#include "evaluate.hpp"
#include "parser.hpp"
#include "values.hpp"

class Sheet {
public:
    // Types text into a cell. A formula starts with =; an empty text clears the cell.
    void set(const std::string& cell, const std::string& text) {
        std::string name = values::upper(values::strip(cell));
        if (!addresses::parse(name)) return;
        std::string typed = values::strip(text);
        forgetReads(name);
        if (!typed.empty()) {
            ExprPtr tree = readEntry(typed);
            entries_[name] = typed;
            trees_[name] = tree;
            auto reads = parser::cellsRead(*tree);
            if (!reads.empty()) {
                for (const std::string& read : reads) readers_[read].insert(name);
                reads_[name] = std::move(reads);
            }
        } else {
            entries_.erase(name);
            trees_.erase(name);
        }
        update(name);
    }

    // What the cell shows. It works nothing out.
    std::string get(const std::string& cell) const {
        auto found = values_.find(values::upper(values::strip(cell)));
        return values::show(found == values_.end() ? nullptr : &found->second);
    }

    // How many cells the last change worked out.
    int evaluated() const { return evaluated_; }

private:
    using Names = std::unordered_set<std::string>;

    std::unordered_map<std::string, std::string> entries_;  // the text as typed
    std::unordered_map<std::string, ExprPtr> trees_;        // its parsed tree
    std::unordered_map<std::string, Value> values_;         // its value, as of the last change
    std::unordered_map<std::string, Names> reads_;          // the cells its formula reads
    std::unordered_map<std::string, Names> readers_;        // the cells whose formulas read it
    int evaluated_ = 0;

    void forgetReads(const std::string& name) {
        auto old = reads_.find(name);
        if (old == reads_.end()) return;
        for (const std::string& read : old->second) {
            Names& of = readers_[read];
            of.erase(name);
            if (of.empty()) readers_.erase(read);
        }
        reads_.erase(old);
    }

    // Works out the changed cell, then pushes the change on to each cell that reads it.
    void update(const std::string& start) {
        evaluate::Read read = [this](const std::string& other) -> const Value* {
            auto found = values_.find(other);
            return found == values_.end() ? nullptr : &found->second;
        };
        int count = 0;
        std::vector<std::pair<std::string, std::set<std::string>>> stack;
        stack.push_back({start, {}});
        while (!stack.empty()) {
            auto [name, path] = std::move(stack.back());
            stack.pop_back();
            count++;
            if (path.count(name) > 0) {
                values_[name] = Value::failure(values::CYCLE);
                continue;
            }
            auto tree = trees_.find(name);
            if (tree == trees_.end()) {
                values_.erase(name);
            } else {
                Value worked = evaluate::value(*tree->second, read);
                values_[name] = std::move(worked);
            }
            auto found = readers_.find(name);
            if (found == readers_.end()) continue;
            std::set<std::string> longer = path;
            longer.insert(name);
            for (const std::string& reader : found->second) stack.push_back({reader, longer});
        }
        evaluated_ = count;
    }

    // The tree for what was typed: a formula, a plain number, or #ERROR! for anything else.
    static ExprPtr readEntry(const std::string& text) {
        if (text[0] == '=') {
            try {
                return parser::parse(text.substr(1));
            } catch (const ParseError&) {
                return parser::make(ErrorExpr{values::BAD});
            }
        }
        auto number = values::parseNumber(text);
        return parser::make(number ? decltype(Expr::node){NumberExpr{*number}} : decltype(Expr::node){ErrorExpr{values::BAD}});
    }
};
