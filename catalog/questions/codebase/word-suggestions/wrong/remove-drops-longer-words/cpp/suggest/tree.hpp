// The prefix tree the suggestions come from.
//
// Each node stands for one character, and the path from the root to a node spells a prefix. A node
// with a count above 0 ends a word, and the count is how many times that word has been searched.
//
//     PrefixTree tree;
//     tree.put("rain", 12);
//     tree.put("rainbow", 30);
//     tree.wordsUnder("rai");   // {rain 12, rainbow 30}, in no particular order
#pragma once

#include <map>
#include <memory>
#include <string>
#include <type_traits>
#include <utility>
#include <vector>

#include "ranking.hpp"

class PrefixTree {
public:
    // How many words the tree holds.
    std::size_t size() const { return words_; }

    // Stores word with count as its count.
    void put(const std::string& word, int count) {
        Node* node = &root_;
        for (char letter : word) {
            auto& child = node->children[letter];
            if (!child) child = std::make_unique<Node>();
            node = child.get();
        }
        if (node->count == 0) words_++;
        node->count = count;
    }

    // Forgets word and its count. Longer words through the same nodes stay.
    void remove(const std::string& word) {
        Node* parent = find(word.substr(0, word.size() - 1));
        if (parent == nullptr) return;
        auto it = parent->children.find(word.back());
        if (it == parent->children.end() || it->second->count == 0) return;
        parent->children.erase(it);
        words_--;
    }

    // How many times word has been searched, or 0 for a word the tree doesn't hold.
    int count(const std::string& word) const {
        const Node* node = find(word);
        return node == nullptr ? 0 : node->count;
    }

    // Every word that starts with prefix, with its count, in no particular order.
    std::vector<Match> wordsUnder(const std::string& prefix) const {
        std::vector<Match> found;
        const Node* start = find(prefix);
        if (start == nullptr) return found;
        if (start->count > 0) found.push_back({prefix, start->count});
        std::vector<std::pair<const Node*, std::string>> stack{{start, prefix}};
        while (!stack.empty()) {
            auto [node, text] = std::move(stack.back());
            stack.pop_back();
            for (const auto& edge : node->children) {
                std::string word = text + edge.first;
                const Node* child = edge.second.get();
                if (child->count > 0) found.push_back({word, child->count});
                stack.emplace_back(child, std::move(word));
            }
        }
        return found;
    }

    // Every word in the tree with its count, for the nightly export.
    std::vector<Match> words() const { return wordsUnder(""); }

    // Nodes in the tree, the root included. The support console shows it to watch memory.
    std::size_t nodes() const {
        std::size_t total = 0;
        std::vector<const Node*> stack{&root_};
        while (!stack.empty()) {
            const Node* node = stack.back();
            stack.pop_back();
            total++;
            for (const auto& edge : node->children) stack.push_back(edge.second.get());
        }
        return total;
    }

private:
    struct Node {
        std::map<char, std::unique_ptr<Node>> children;
        int count = 0;
    };

    Node root_;
    std::size_t words_ = 0;

    Node* find(const std::string& prefix) { return const_cast<Node*>(std::as_const(*this).find(prefix)); }

    // The node prefix leads to, or nullptr when the tree has no such path.
    const Node* find(const std::string& prefix) const {
        const Node* node = &root_;
        for (char letter : prefix) {
            auto it = node->children.find(letter);
            if (it == node->children.end()) return nullptr;
            node = it->second.get();
        }
        return node;
    }
};
