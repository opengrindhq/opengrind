// Works out a formula's tree. Other cells are read through a function the sheet passes in.
#pragma once

#include <cmath>
#include <functional>
#include <string>
#include <vector>

#include "addresses.hpp"
#include "parser.hpp"
#include "values.hpp"

namespace evaluate {

// Gives another cell's value, or nullptr when that cell is empty.
using Read = std::function<const Value*(const std::string&)>;

inline Value apply(char op, double left, double right) {
    switch (op) {
        case '+': return Value::of(left + right);
        case '-': return Value::of(left - right);
        case '*': return Value::of(left * right);
        default:
            if (right == 0) return Value::failure(values::DIV_ZERO);
            return Value::of(std::floor(left / right));
    }
}

inline Value call(const std::string& function, const std::vector<Value>& items) {
    if (function == "SUM") {
        double total = 0;
        for (const Value& item : items) total += item.number;
        return Value::of(total);
    }
    if (items.empty()) return Value::of(0);
    double best = items[0].number;
    for (const Value& item : items) {
        if (function == "MIN" ? item.number < best : item.number > best) best = item.number;
    }
    return Value::of(best);
}

inline Value value(const Expr& tree, const Read& read);

// Every value a function is given. Empty cells inside a range are left out.
inline std::vector<Value> arguments(const std::vector<ExprPtr>& args, const Read& read) {
    std::vector<Value> items;
    for (const ExprPtr& arg : args) {
        if (auto* range = std::get_if<RangeExpr>(&arg->node)) {
            for (const std::string& name : addresses::cellsBetween(range->first, range->last)) {
                if (const Value* found = read(name)) items.push_back(*found);
            }
        } else {
            items.push_back(value(*arg, read));
        }
    }
    return items;
}

// The value of tree.
inline Value value(const Expr& tree, const Read& read) {
    if (auto* number = std::get_if<NumberExpr>(&tree.node)) return Value::of(number->value);
    if (auto* error = std::get_if<ErrorExpr>(&tree.node)) return Value::failure(error->value);
    if (auto* ref = std::get_if<RefExpr>(&tree.node)) {
        const Value* found = read(addresses::name(ref->column, ref->row));
        return found == nullptr ? Value::of(0) : *found;
    }
    if (auto* negate = std::get_if<NegateExpr>(&tree.node)) {
        Value inner = value(*negate->operand, read);
        return inner.isError() ? inner : Value::of(-inner.number);
    }
    if (auto* binary = std::get_if<BinaryExpr>(&tree.node)) {
        std::vector<Value> sides{value(*binary->left, read), value(*binary->right, read)};
        if (const Value* error = values::firstError(sides)) return *error;
        return apply(binary->op, sides[0].number, sides[1].number);
    }
    const CallExpr& fn = std::get<CallExpr>(tree.node);
    std::vector<Value> items = arguments(fn.args, read);
    if (const Value* error = values::firstError(items)) return *error;
    return call(fn.function, items);
}

}  // namespace evaluate
