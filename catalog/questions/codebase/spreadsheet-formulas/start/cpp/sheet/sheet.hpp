// The sheet: what was typed into each cell, and what each cell shows.
#pragma once

#include <functional>
#include <string>
#include <unordered_map>
#include <unordered_set>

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
        if (!typed.empty()) {
            entries_[name] = typed;
            trees_[name] = readEntry(typed);
        } else {
            entries_.erase(name);
            trees_.erase(name);
        }
        recalculate();
    }

    // What the cell shows.
    std::string get(const std::string& cell) const {
        auto found = values_.find(values::upper(values::strip(cell)));
        return values::show(found == values_.end() ? nullptr : &found->second);
    }

private:
    std::unordered_map<std::string, std::string> entries_;  // the text as typed
    std::unordered_map<std::string, ExprPtr> trees_;        // its parsed tree
    std::unordered_map<std::string, Value> values_;         // its value, as of the last change

    // Works out every cell again, each one after the cells it reads.
    void recalculate() {
        values_.clear();
        std::unordered_set<std::string> inProgress;
        std::function<const Value*(const std::string&)> valueOf = [&](const std::string& name) -> const Value* {
            auto known = values_.find(name);
            if (known != values_.end()) return &known->second;
            auto tree = trees_.find(name);
            if (tree == trees_.end()) return nullptr;
            static const Value loop = Value::failure(values::CYCLE);
            if (inProgress.count(name) > 0) return &loop;
            inProgress.insert(name);
            Value worked = evaluate::value(*tree->second, valueOf);
            inProgress.erase(name);
            return &(values_[name] = std::move(worked));
        };
        for (const auto& item : trees_) valueOf(item.first);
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
