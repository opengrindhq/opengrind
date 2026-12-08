// The prefix tree the suggestions come from.
//
// Each node stands for one character, and the path from the root to a node spells a prefix. A node
// with a count above 0 ends a word, and the count is how many times that word has been searched.
//
// Every node also keeps its best words: the first MAX_SUGGESTIONS words under it in the box's order.
// A suggestion reads them and nothing else. A count that changes updates the best words of the nodes
// on its word's path only.
//
//     PrefixTree tree;
//     tree.add("rain", 12);
//     tree.add("rainbow", 30);
//     tree.best("rai", 5);       // {"rainbow", "rain"}
#pragma once

#include <algorithm>
#include <map>
#include <memory>
#include <string>
#include <utility>
#include <vector>

#include "ranking.hpp"

class PrefixTree {
public:
    // How many words the tree holds.
    std::size_t size() const { return words_; }

    // Stores word with count as its count. A count of 0 takes the word out.
    void put(const std::string& word, int count) {
        std::vector<Node*> path{&root_};
        Node* node = &root_;
        for (char letter : word) {
            auto it = node->children.find(letter);
            if (it == node->children.end()) {
                if (count == 0) return;
                it = node->children.emplace(letter, std::make_unique<Node>()).first;
            }
            node = it->second.get();
            path.push_back(node);
        }
        int old = node->count;
        if (old == count) return;
        if (old == 0) words_++;
        else if (count == 0) words_--;
        node->count = count;
        Match newKey{word, count};
        for (std::size_t depth = word.size() + 1; depth-- > 0;) {
            Node* at = path[depth];
            if (count > old) {
                if (!raise(at->top, newKey)) break;
            } else if (indexOf(at->top, word) >= 0) {
                at->top.erase(at->top.begin() + indexOf(at->top, word));
            } else {
                break;  // not among this node's best, so not among any node's above it
            }
        }
    }

    // Adds count to word's count; a new word starts with count.
    void add(const std::string& word, int count) { put(word, this->count(word) + count); }

    // Forgets word and its count. Longer words through the same nodes stay.
    void remove(const std::string& word) { put(word, 0); }

    // How many times word has been searched, or 0 for a word the tree doesn't hold.
    int count(const std::string& word) const {
        const Node* node = find(word);
        return node == nullptr ? 0 : node->count;
    }

    // The first k words that start with prefix, in the box's order. k is at most MAX_SUGGESTIONS.
    std::vector<std::string> best(const std::string& prefix, int k) const {
        std::vector<std::string> shown;
        const Node* node = find(prefix);
        if (node == nullptr) return shown;
        for (const Match& match : node->top) {
            if (static_cast<int>(shown.size()) == k) break;
            shown.push_back(match.word);
        }
        return shown;
    }

    // Every word that starts with prefix, with its count, in no particular order.
    std::vector<Match> wordsUnder(const std::string& prefix) const {
        std::vector<Match> found;
        const Node* start = find(prefix);
        if (start == nullptr) return found;
        std::vector<std::pair<const Node*, std::string>> stack{{start, prefix}};
        while (!stack.empty()) {
            auto [node, text] = std::move(stack.back());
            stack.pop_back();
            if (node->count > 0) found.push_back({text, node->count});
            for (const auto& edge : node->children) stack.emplace_back(edge.second.get(), text + edge.first);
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
        std::vector<Match> top;  // the best words under this node, itself included, best first
    };

    Node root_;
    std::size_t words_ = 0;

    // Moves a word whose count went up within one node's best words. False when it isn't among them.
    static bool raise(std::vector<Match>& top, const Match& newKey) {
        int at = indexOf(top, newKey.word);
        if (at >= 0) {
            top.erase(top.begin() + at);
        } else if (top.size() == ranking::MAX_SUGGESTIONS && !ranking::before(newKey, top.back())) {
            return false;
        }
        top.insert(std::lower_bound(top.begin(), top.end(), newKey, ranking::before), newKey);
        if (top.size() > ranking::MAX_SUGGESTIONS) top.pop_back();
        return true;
    }

    // A node's best words worked out again from its own word and its children's best words.
    static std::vector<Match> bestOf(const Node& node, const std::string& text) {
        std::vector<Match> keys;
        if (node.count > 0) keys.push_back({text, node.count});
        for (const auto& edge : node.children) keys.insert(keys.end(), edge.second->top.begin(), edge.second->top.end());
        std::sort(keys.begin(), keys.end(), ranking::before);
        if (keys.size() > ranking::MAX_SUGGESTIONS) keys.resize(ranking::MAX_SUGGESTIONS);
        return keys;
    }

    static int indexOf(const std::vector<Match>& top, const std::string& word) {
        for (std::size_t i = 0; i < top.size(); i++) {
            if (top[i].word == word) return static_cast<int>(i);
        }
        return -1;
    }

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
