// The kinds the C++ harness builds beyond lists, trees and linked lists (their JSON
// is in docs/catalog-format.md). main.cpp defines OPENGRIND_KIND_<NAME> for each kind its signature
// uses and includes this file before the solution, so a question gets only its own `Node`.
// It comes after opengrind_runtime.hpp and is compiled with every solution that needs it: keep it small.
#pragma once

namespace opengrind::kinds {

// Counts calls to a provided API or global; the call after `limit` fails the test.
struct CallLimit {
    long long limit = -1;
    long long calls = 0;
    void count(const char* name) {
        if (++calls > limit && limit >= 0) api_failure(std::string("called ") + name + " more than " + std::to_string(limit) + " times");
    }
};

}  // namespace opengrind::kinds

// ------------------------------------------------------------------ graph, n-ary tree

#if defined(OPENGRIND_KIND_GRAPH) || defined(OPENGRIND_KIND_NARYTREE)
namespace opengrind::kinds {

// [[val, [positions of the linked nodes]], ...]; position 0 is the node passed, [] is null.
template <class N, std::vector<N*> N::*links>
N* from_records(const Json& j) {
    if (j.kind == Json::Kind::Null) return nullptr;
    if (j.kind == Json::Kind::String) return node_at<N>(j);
    if (j.kind != Json::Kind::Array) throw std::invalid_argument("expected an array of [val, [positions]] records, got " + brief(j));
    std::vector<N*> nodes;
    for (const auto& record : j.items) {
        if (record.kind != Json::Kind::Array || record.size() != 2 || record[1].kind != Json::Kind::Array)
            throw std::invalid_argument("expected a [val, [positions]] record, got " + brief(record));
        nodes.push_back(new N(Conv<int>::from(record[0])));
    }
    built(j, typeid(N), std::vector<void*>(nodes.begin(), nodes.end()));
    for (std::size_t i = 0; i < nodes.size(); ++i)
        for (const auto& position : j.items[i][1].items) (nodes[i]->*links).push_back(nodes[record_position(position, nodes.size())]);
    return nodes.empty() ? nullptr : nodes[0];
}

// Numbered depth-first from the returned node, following each list in order; a node met again
// keeps its first number.
template <class N, std::vector<N*> N::*links>
Json to_records(const N* root, const char* what) {
    Json out = Json::array();
    if (!root) return out;
    NewNodes fresh;
    std::unordered_map<const N*, long long> number;
    std::vector<const N*> order, stack{root};
    while (!stack.empty()) {
        const N* node = stack.back();
        stack.pop_back();
        if (number.count(node)) continue;
        if (order.size() >= kMaxNodes) throw std::length_error(std::string("the returned ") + what + " has more than 1,000,000 nodes");
        fresh.check(node);
        number.emplace(node, static_cast<long long>(order.size()));
        order.push_back(node);
        const auto& list = node->*links;
        for (auto it = list.rbegin(); it != list.rend(); ++it)
            if (*it) stack.push_back(*it);
    }
    for (const N* node : order) {
        Json linked = Json::array();
        for (const N* other : node->*links) linked.items.push_back(other ? Json::of_int(number[other]) : Json());
        Json record = Json::array();
        record.items.push_back(Json::of_int(node->val));
        record.items.push_back(std::move(linked));
        out.items.push_back(std::move(record));
    }
    return out;
}

}  // namespace opengrind::kinds
#endif

#ifdef OPENGRIND_KIND_GRAPH
struct Node {
    int val;
    vector<Node*> neighbors;
    Node() : val(0) {}
    Node(int _val) : val(_val) {}
    Node(int _val, vector<Node*> _neighbors) : val(_val), neighbors(_neighbors) {}
};

template <>
struct opengrind::Conv<Node*> {
    static Node* from(const Json& j) { return kinds::from_records<Node, &Node::neighbors>(j); }
    static Json to(const Node* node) { return kinds::to_records<Node, &Node::neighbors>(node, "graph"); }
};
[[maybe_unused]] static const bool opengrind_graph = opengrind::register_hidden("graph", opengrind::hidden_value<Node*>());
#endif

#ifdef OPENGRIND_KIND_NARYTREE
struct Node {
    int val;
    vector<Node*> children;
    Node() : val(0) {}
    Node(int _val) : val(_val) {}
    Node(int _val, vector<Node*> _children) : val(_val), children(_children) {}
};

template <>
struct opengrind::Conv<Node*> {
    static Node* from(const Json& j) { return kinds::from_records<Node, &Node::children>(j); }
    static Json to(const Node* root) { return kinds::to_records<Node, &Node::children>(root, "tree"); }
};
[[maybe_unused]] static const bool opengrind_narytree = opengrind::register_hidden("narytree", opengrind::hidden_value<Node*>());
#endif

// ------------------------------------------------------------------ list with random pointers

#ifdef OPENGRIND_KIND_RANDOMLIST
struct Node {
    int val;
    Node* next;
    Node* random;
    Node() : val(0), next(nullptr), random(nullptr) {}
    Node(int _val) : val(_val), next(nullptr), random(nullptr) {}
    Node(int _val, Node* _next, Node* _random) : val(_val), next(_next), random(_random) {}
};

// [[val, position of random or null], ...] in list order; [] is null.
template <>
struct opengrind::Conv<Node*> {
    static Node* from(const Json& j) {
        if (j.kind == Json::Kind::Null) return nullptr;
        if (j.kind == Json::Kind::String) return node_at<Node>(j);
        if (j.kind != Json::Kind::Array) throw std::invalid_argument("expected an array of [val, random] records, got " + brief(j));
        std::vector<Node*> nodes;
        for (const auto& record : j.items) {
            if (record.kind != Json::Kind::Array || record.size() != 2) throw std::invalid_argument("expected a [val, random] record, got " + brief(record));
            nodes.push_back(new Node(Conv<int>::from(record[0])));
            if (nodes.size() > 1) nodes[nodes.size() - 2]->next = nodes.back();
        }
        built(j, typeid(Node), std::vector<void*>(nodes.begin(), nodes.end()));
        for (std::size_t i = 0; i < nodes.size(); ++i)
            if (j.items[i][1].kind != Json::Kind::Null) nodes[i]->random = nodes[record_position(j.items[i][1], nodes.size())];
        return nodes.empty() ? nullptr : nodes[0];
    }
    static Json to(const Node* head) {
        NewNodes fresh;
        std::unordered_map<const Node*, long long> index;
        std::vector<const Node*> order;
        for (const Node* node = head; node; node = node->next) {
            if (order.size() >= kMaxNodes) throw std::length_error("the returned linked list has more than 1,000,000 nodes (is there a cycle?)");
            fresh.check(node);
            index.emplace(node, static_cast<long long>(order.size()));
            order.push_back(node);
        }
        Json out = Json::array();
        for (std::size_t i = 0; i < order.size(); ++i) {
            Json record = Json::array();
            record.items.push_back(Json::of_int(order[i]->val));
            if (!order[i]->random) {
                record.items.push_back(Json());
            } else {
                auto at = index.find(order[i]->random);
                if (at == index.end()) throw CaseFailure{"the random pointer of node " + std::to_string(i) + " points outside the returned list", "exception", std::nullopt};
                record.items.push_back(Json::of_int(at->second));
            }
            out.items.push_back(std::move(record));
        }
        return out;
    }
};
[[maybe_unused]] static const bool opengrind_randomlist = opengrind::register_hidden("randomlist", opengrind::hidden_value<Node*>());
#endif

// ------------------------------------------------------------------ tree with next pointers

#ifdef OPENGRIND_KIND_NEXTTREE
struct Node {
    int val;
    Node* left;
    Node* right;
    Node* next;
    Node() : val(0), left(nullptr), right(nullptr), next(nullptr) {}
    Node(int _val) : val(_val), left(nullptr), right(nullptr), next(nullptr) {}
    Node(int _val, Node* _left, Node* _right, Node* _next) : val(_val), left(_left), right(_right), next(_next) {}
};

// In: level order with nulls, next pointers null. Out: each level's values, from its leftmost node
// along next.
template <>
struct opengrind::Conv<Node*> {
    static Node* from(const Json& j) {
        if (j.kind == Json::Kind::Null) return nullptr;
        if (j.kind == Json::Kind::String) return node_at<Node>(j);
        if (j.kind != Json::Kind::Array) throw std::invalid_argument("expected a level-order array for a tree, got " + brief(j));
        const auto& v = j.items;
        std::vector<void*> nodes(v.size(), nullptr);
        Node* root = v.empty() || v[0].kind == Json::Kind::Null ? nullptr : new Node(Conv<int>::from(v[0]));
        if (root) nodes[0] = root;
        std::vector<Node*> queue;
        if (root) queue.push_back(root);
        for (std::size_t front = 0, i = 1; front < queue.size() && i < v.size(); ++front) {
            for (Node** child : {&queue[front]->left, &queue[front]->right}) {
                if (i < v.size() && v[i].kind != Json::Kind::Null) {
                    *child = new Node(Conv<int>::from(v[i]));
                    nodes[i] = *child;
                    queue.push_back(*child);
                }
                ++i;
            }
        }
        built(j, typeid(Node), std::move(nodes));
        return root;
    }
    static Json to(const Node* root) {
        Json out = Json::array();
        NewNodes fresh;
        std::vector<const Node*> level;
        if (root) level.push_back(root);
        std::vector<std::vector<const Node*>> levels;
        std::size_t total = 0;
        while (!level.empty()) {
            std::vector<const Node*> below;
            for (const Node* node : level) {
                fresh.check(node);
                if (node->left) below.push_back(node->left);
                if (node->right) below.push_back(node->right);
            }
            total += level.size();
            if (total > kMaxNodes) throw std::length_error("the returned tree has more than 1,000,000 nodes (is there a cycle?)");
            levels.push_back(std::move(level));
            level = std::move(below);
        }
        for (const auto& nodes : levels) {
            Json values = Json::array();
            std::size_t steps = 0;
            for (const Node* node = nodes[0]; node; node = node->next) {
                if (++steps > total) throw CaseFailure{"next pointers loop", "exception", std::nullopt};
                fresh.check(node);
                values.items.push_back(Json::of_int(node->val));
            }
            out.items.push_back(std::move(values));
        }
        return out;
    }
};
[[maybe_unused]] static const bool opengrind_nexttree = opengrind::register_hidden("nexttree", opengrind::hidden_value<Node*>());
#endif

// ------------------------------------------------------------------ multilevel list

#ifdef OPENGRIND_KIND_MULTILEVEL
struct Node {
    int val;
    Node* prev;
    Node* next;
    Node* child;
    Node() : val(0), prev(nullptr), next(nullptr), child(nullptr) {}
    Node(int _val) : val(_val), prev(nullptr), next(nullptr), child(nullptr) {}
    Node(int _val, Node* _prev, Node* _next, Node* _child) : val(_val), prev(_prev), next(_next), child(_child) {}
};

// [[val, position of next or null, position of child or null], ...]; position 0 is the head.
// Every prev is the node whose next it is.
template <>
struct opengrind::Conv<Node*> {
    static Node* from(const Json& j) {
        if (j.kind == Json::Kind::Null) return nullptr;
        if (j.kind == Json::Kind::String) return node_at<Node>(j);
        if (j.kind != Json::Kind::Array) throw std::invalid_argument("expected an array of [val, next, child] records, got " + brief(j));
        std::vector<Node*> nodes;
        for (const auto& record : j.items) {
            if (record.kind != Json::Kind::Array || record.size() != 3) throw std::invalid_argument("expected a [val, next, child] record, got " + brief(record));
            nodes.push_back(new Node(Conv<int>::from(record[0])));
        }
        built(j, typeid(Node), std::vector<void*>(nodes.begin(), nodes.end()));
        for (std::size_t i = 0; i < nodes.size(); ++i) {
            if (j.items[i][1].kind != Json::Kind::Null) {
                nodes[i]->next = nodes[record_position(j.items[i][1], nodes.size())];
                nodes[i]->next->prev = nodes[i];
            }
            if (j.items[i][2].kind != Json::Kind::Null) nodes[i]->child = nodes[record_position(j.items[i][2], nodes.size())];
        }
        return nodes.empty() ? nullptr : nodes[0];
    }
    // Numbered depth-first from the head, next before child; then every next's prev must point back.
    static Json to(const Node* head) {
        Json out = Json::array();
        if (!head) return out;
        NewNodes fresh;
        std::unordered_map<const Node*, long long> number;
        std::vector<const Node*> order, stack{head};
        while (!stack.empty()) {
            const Node* node = stack.back();
            stack.pop_back();
            if (number.count(node)) continue;
            if (order.size() >= kMaxNodes) throw std::length_error("the returned list has more than 1,000,000 nodes");
            fresh.check(node);
            number.emplace(node, static_cast<long long>(order.size()));
            order.push_back(node);
            if (node->child) stack.push_back(node->child);
            if (node->next) stack.push_back(node->next);
        }
        auto position = [&](const Node* node) { return node ? Json::of_int(number[node]) : Json(); };
        for (const Node* node : order) {
            Json record = Json::array();
            record.items.push_back(Json::of_int(node->val));
            record.items.push_back(position(node->next));
            record.items.push_back(position(node->child));
            out.items.push_back(std::move(record));
        }
        if (head->prev) throw CaseFailure{"the head's prev isn't null", "exception", std::nullopt};
        for (std::size_t i = 0; i < order.size(); ++i)
            if (order[i]->next && order[i]->next->prev != order[i])
                throw CaseFailure{"prev of the node after position " + std::to_string(i) + " doesn't point back to it", "exception", std::nullopt};
        return out;
    }
};
[[maybe_unused]] static const bool opengrind_multilevel = opengrind::register_hidden("multilevel", opengrind::hidden_value<Node*>());
#endif

// ------------------------------------------------------------------ doubly linked list

#ifdef OPENGRIND_KIND_DLIST
struct Node {
    int val;
    Node* prev;
    Node* next;
    Node() : val(0), prev(nullptr), next(nullptr) {}
    Node(int _val) : val(_val), prev(nullptr), next(nullptr) {}
    Node(int _val, Node* _prev, Node* _next) : val(_val), prev(_prev), next(_next) {}
};

// In: the values in order.
template <>
struct opengrind::Conv<Node*> {
    static Node* from(const Json& j) {
        if (j.kind == Json::Kind::Null) return nullptr;
        if (j.kind == Json::Kind::String) return node_at<Node>(j);
        if (j.kind != Json::Kind::Array) throw std::invalid_argument("expected an array of values for a list, got " + brief(j));
        std::vector<Node*> nodes;
        for (const auto& v : j.items) nodes.push_back(new Node(Conv<int>::from(v)));
        built(j, typeid(Node), std::vector<void*>(nodes.begin(), nodes.end()));
        for (std::size_t i = 0; i + 1 < nodes.size(); ++i) {
            nodes[i]->next = nodes[i + 1];
            nodes[i + 1]->prev = nodes[i];
        }
        return nodes.empty() ? nullptr : nodes[0];
    }
    // The values along next; every node's prev must point to the one before it, which also rules out a loop.
    static Json to(const Node* head) {
        Json out = Json::array();
        if (!head) return out;
        if (head->prev) throw CaseFailure{"the head's prev isn't null", "exception", std::nullopt};
        NewNodes fresh;
        for (const Node* node = head; node; node = node->next) {
            if (out.items.size() >= kMaxNodes) throw std::length_error("the returned list has more than 1,000,000 nodes");
            fresh.check(node);
            out.items.push_back(Json::of_int(node->val));
            if (node->next && node->next->prev != node)
                throw CaseFailure{"prev of the node after position " + std::to_string(out.items.size() - 1) + " doesn't point back to it", "exception", std::nullopt};
        }
        return out;
    }
};
[[maybe_unused]] static const bool opengrind_dlist = opengrind::register_hidden("dlist", opengrind::hidden_value<Node*>());
#endif

// ------------------------------------------------------------------ a tree turned into a list

#ifdef OPENGRIND_KIND_TREELIST
struct Node {
    int val;
    Node* left;
    Node* right;
    Node() : val(0), left(nullptr), right(nullptr) {}
    Node(int _val) : val(_val), left(nullptr), right(nullptr) {}
    Node(int _val, Node* _left, Node* _right) : val(_val), left(_left), right(_right) {}
};

// In: level order with nulls. Out: a list, with right as next and left as previous.
template <>
struct opengrind::Conv<Node*> {
    static Node* from(const Json& j) {
        if (j.kind == Json::Kind::Null) return nullptr;
        if (j.kind == Json::Kind::String) return node_at<Node>(j);
        if (j.kind != Json::Kind::Array) throw std::invalid_argument("expected a level-order array for a tree, got " + brief(j));
        const auto& v = j.items;
        std::vector<void*> nodes(v.size(), nullptr);
        Node* root = v.empty() || v[0].kind == Json::Kind::Null ? nullptr : new Node(Conv<int>::from(v[0]));
        if (root) nodes[0] = root;
        std::vector<Node*> queue;
        if (root) queue.push_back(root);
        for (std::size_t front = 0, i = 1; front < queue.size() && i < v.size(); ++front) {
            for (Node** child : {&queue[front]->left, &queue[front]->right}) {
                if (i < v.size() && v[i].kind != Json::Kind::Null) {
                    *child = new Node(Conv<int>::from(v[i]));
                    nodes[i] = *child;
                    queue.push_back(*child);
                }
                ++i;
            }
        }
        built(j, typeid(Node), std::move(nodes));
        return root;
    }
    // The values along right; every node's left must point to the one before it, which also rules out a loop.
    static Json to(const Node* head) {
        Json out = Json::array();
        if (!head) return out;
        if (head->left) throw CaseFailure{"the head's left isn't null", "exception", std::nullopt};
        NewNodes fresh;
        for (const Node* node = head; node; node = node->right) {
            if (out.items.size() >= kMaxNodes) throw std::length_error("the returned list has more than 1,000,000 nodes");
            fresh.check(node);
            out.items.push_back(Json::of_int(node->val));
            if (node->right && node->right->left != node)
                throw CaseFailure{"left of the node after position " + std::to_string(out.items.size() - 1) + " doesn't point back to it", "exception", std::nullopt};
        }
        return out;
    }
};
[[maybe_unused]] static const bool opengrind_treelist = opengrind::register_hidden("treelist", opengrind::hidden_value<Node*>());
#endif

// ------------------------------------------------------------------ quad tree

#ifdef OPENGRIND_KIND_QUADTREE
struct Node {
    bool val;
    bool isLeaf;
    Node* topLeft;
    Node* topRight;
    Node* bottomLeft;
    Node* bottomRight;
    Node() : Node(false, false) {}
    Node(bool _val) : Node(_val, false) {}
    Node(bool _val, bool _isLeaf) : Node(_val, _isLeaf, nullptr, nullptr, nullptr, nullptr) {}
    Node(bool _val, bool _isLeaf, Node* _topLeft, Node* _topRight, Node* _bottomLeft, Node* _bottomRight)
        : val(_val), isLeaf(_isLeaf), topLeft(_topLeft), topRight(_topRight), bottomLeft(_bottomLeft), bottomRight(_bottomRight) {}
};

// A leaf is 0 or 1 (its val); an internal node [topLeft, topRight, bottomLeft, bottomRight].
// Positions are preorder.
template <>
struct opengrind::Conv<Node*> {
    static Node* build(const Json& j, std::vector<void*>& nodes) {
        if (j.kind == Json::Kind::Null) return nullptr;
        if (j.kind == Json::Kind::Int && (j.integer == 0 || j.integer == 1)) {
            nodes.push_back(new Node(j.integer == 1, true));
            return static_cast<Node*>(nodes.back());
        }
        if (j.kind != Json::Kind::Array || j.size() != 4) throw std::invalid_argument("expected 0, 1 or four quadrants, got " + brief(j));
        Node* node = new Node(false, false);
        nodes.push_back(node);
        node->topLeft = build(j[0], nodes);
        node->topRight = build(j[1], nodes);
        node->bottomLeft = build(j[2], nodes);
        node->bottomRight = build(j[3], nodes);
        return node;
    }
    static Node* from(const Json& j) {
        if (j.kind == Json::Kind::String) return node_at<Node>(j);
        std::vector<void*> nodes;
        Node* root = build(j, nodes);
        built(j, typeid(Node), std::move(nodes));
        return root;
    }
    static Json encode(const Node* node, const NewNodes& fresh, std::size_t& count, int depth) {
        fresh.check(node);
        if (++count > kMaxNodes || depth > 1000) throw std::length_error("the returned quad tree has more than 1,000,000 nodes or 1,000 levels (is there a cycle?)");
        if (node->isLeaf) return Json::of_int(node->val ? 1 : 0);
        Json out = Json::array();
        for (const Node* child : {node->topLeft, node->topRight, node->bottomLeft, node->bottomRight}) {
            if (!child) throw CaseFailure{"an internal node is missing a child", "exception", std::nullopt};
            out.items.push_back(encode(child, fresh, count, depth + 1));
        }
        return out;
    }
    static Json to(const Node* root) {
        if (!root) return Json();
        std::size_t count = 0;
        return encode(root, NewNodes{}, count, 0);
    }
};
[[maybe_unused]] static const bool opengrind_quadtree = opengrind::register_hidden("quadtree", opengrind::hidden_value<Node*>());
#endif

// ------------------------------------------------------------------ nested integer

#ifdef OPENGRIND_KIND_NESTED
// An integer, or a list of nested integers. NestedInteger() is an empty list.
class NestedInteger {
public:
    NestedInteger() {}
    NestedInteger(int value) : integer_(true), value_(value) {}
    bool isInteger() const { return integer_; }
    int getInteger() const { return integer_ ? value_ : 0; }
    void setInteger(int value) {
        integer_ = true;
        value_ = value;
    }
    void add(const NestedInteger& ni) { list_.push_back(ni); }
    const vector<NestedInteger>& getList() const {
        static const vector<NestedInteger> none;
        return integer_ ? none : list_;
    }

private:
    bool integer_ = false;
    int value_ = 0;
    vector<NestedInteger> list_;
};

template <>
struct opengrind::Conv<NestedInteger> {
    static NestedInteger from(const Json& j) {
        if (j.kind != Json::Kind::Array) return NestedInteger(Conv<int>::from(j));
        NestedInteger out;
        for (const auto& item : j.items) out.add(from(item));
        return out;
    }
    static Json to(const NestedInteger& n) {
        if (n.isInteger()) return Json::of_int(n.getInteger());
        Json out = Json::array();
        for (const auto& item : n.getList()) out.items.push_back(to(item));
        return out;
    }
};
#endif

// ------------------------------------------------------------------ employee

#ifdef OPENGRIND_KIND_EMPLOYEE
class Employee {
public:
    int id = 0;
    int importance = 0;
    vector<int> subordinates;
};

// [id, importance, [subordinate ids]]
template <>
struct opengrind::Conv<Employee*> {
    static Employee* from(const Json& j) {
        if (j.kind == Json::Kind::Null) return nullptr;
        if (j.kind != Json::Kind::Array || j.size() != 3) throw std::invalid_argument("expected [id, importance, [subordinates]], got " + brief(j));
        Employee* e = new Employee;
        e->id = Conv<int>::from(j[0]);
        e->importance = Conv<int>::from(j[1]);
        e->subordinates = Conv<vector<int>>::from(j[2]);
        return e;
    }
    static Json to(const Employee* e) {
        if (!e) return Json();
        Json out = Json::array();
        out.items.push_back(Json::of_int(e->id));
        out.items.push_back(Json::of_int(e->importance));
        out.items.push_back(Conv<vector<int>>::to(e->subordinates));
        return out;
    }
};
#endif

// ------------------------------------------------------------------ provided APIs

#ifdef OPENGRIND_KIND_MOUNTAIN
class MountainArray;
template <>
struct opengrind::Conv<MountainArray> {
    static MountainArray from(const Json& j);
    static Json to(const MountainArray& m);
};

// Copies share the values and the count of calls to get.
class MountainArray {
public:
    int get(int index) const {
        state_->gets.count("get");
        if (index < 0 || static_cast<std::size_t>(index) >= state_->values.size())
            throw std::out_of_range("get(" + std::to_string(index) + ") is out of range");
        return state_->values[static_cast<std::size_t>(index)];
    }
    int length() const { return static_cast<int>(state_->values.size()); }

private:
    friend struct opengrind::Conv<MountainArray>;
    struct State {
        vector<int> values;
        opengrind::kinds::CallLimit gets;
    };
    std::shared_ptr<State> state_ = std::make_shared<State>();
};

inline MountainArray opengrind::Conv<MountainArray>::from(const Json& j) {
    MountainArray m;
    m.state_->values = Conv<vector<int>>::from(j);
    m.state_->gets.limit = max_calls(j);
    return m;
}
inline opengrind::Json opengrind::Conv<MountainArray>::to(const MountainArray& m) { return Conv<vector<int>>::to(m.state_->values); }
#endif

#ifdef OPENGRIND_KIND_MASTER
class Master;
template <>
struct opengrind::Conv<Master> {
    static Master from(const Json& j);
    static Json to(const Master& m);
};

// guess(word): how many positions match the secret (-1 if the lengths differ). After `guesses`
// calls it only returns -1. As an answer: whether the secret was guessed in time.
class Master {
public:
    int guess(const string& word) {
        State& s = *state_;
        if (++s.calls > s.guesses || word.size() != s.secret.size()) return -1;
        int matches = 0;
        for (std::size_t i = 0; i < word.size(); ++i) matches += word[i] == s.secret[i];
        if (word == s.secret) s.found = true;
        return matches;
    }

private:
    friend struct opengrind::Conv<Master>;
    struct State {
        string secret;
        long long guesses = 0;
        long long calls = 0;
        bool found = false;
    };
    std::shared_ptr<State> state_ = std::make_shared<State>();
};

inline Master opengrind::Conv<Master>::from(const Json& j) {
    const Json* secret = j.find("secret");
    const Json* guesses = j.find("guesses");
    if (j.kind != Json::Kind::Object || !secret || !guesses) bad_test_data("a master needs \"secret\" and \"guesses\", got " + brief(j));
    Master m;
    m.state_->secret = Conv<string>::from(*secret);
    m.state_->guesses = Conv<long long>::from(*guesses);
    return m;
}
inline opengrind::Json opengrind::Conv<Master>::to(const Master& m) { return Json::of_bool(m.state_->found); }
#endif

#ifdef OPENGRIND_KIND_FORMULA
// f(x, y) of a hidden formula, increasing in x and y. The test value is the formula's id, 1..9.
class CustomFunction {
public:
    explicit CustomFunction(int id) : id_(id) {}
    int f(int x, int y) {
        __int128 a = x, b = y, v = 0;
        switch (id_) {
            case 1: v = a + b; break;
            case 2: v = a * b; break;
            case 3: v = a * a + b; break;
            case 4: v = a + b * b; break;
            case 5: v = a * a + b * b; break;
            case 6: v = a * b + a + b; break;
            case 7: v = 2 * a + 3 * b; break;
            case 8: v = a * a * a + b; break;
            default: v = a + b * b * b; break;
        }
        return static_cast<int>(std::clamp<__int128>(v, INT_MIN, INT_MAX));  // past the tested range: saturated, still increasing
    }
    int id() const { return id_; }

private:
    int id_;
};

template <>
struct opengrind::Conv<CustomFunction> {
    static CustomFunction from(const Json& j) {
        int id = Conv<int>::from(j);
        if (id < 1 || id > 9) bad_test_data("there is no formula " + std::to_string(id));
        return CustomFunction(id);
    }
    static Json to(const CustomFunction& fn) { return Json::of_int(fn.id()); }
};
#endif

#ifdef OPENGRIND_KIND_ITERATOR
class Iterator;
template <>
struct opengrind::Conv<Iterator> {
    static Iterator from(const Json& j);
    static Json to(const Iterator& it);
};

// Over a list of ints. A copy goes on from the same place on its own.
class Iterator {
public:
    Iterator(const vector<int>& nums) : values_(std::make_shared<const vector<int>>(nums)) {}
    Iterator(const Iterator& iter) = default;
    int next() {
        if (at_ >= values_->size()) throw std::out_of_range("next() called with no elements left");
        return (*values_)[at_++];
    }
    bool hasNext() const { return at_ < values_->size(); }

private:
    friend struct opengrind::Conv<Iterator>;
    std::shared_ptr<const vector<int>> values_;
    std::size_t at_ = 0;
};

inline Iterator opengrind::Conv<Iterator>::from(const Json& j) { return Iterator(Conv<vector<int>>::from(j)); }
inline opengrind::Json opengrind::Conv<Iterator>::to(const Iterator& it) {
    return Conv<vector<int>>::to(vector<int>(it.values_->begin() + static_cast<std::ptrdiff_t>(it.at_), it.values_->end()));
}
#endif


// ------------------------------------------------------------------ provided objects with hidden state
//
// Each is built from the test's hidden data; a copy shares the state, and every call counts against
// the parameter's maxCalls. As an answer (a robot) or a plain argument, `to` gives the data back.

#ifdef OPENGRIND_KIND_MATRIX
class BinaryMatrix;
template <>
struct opengrind::Conv<BinaryMatrix> {
    static BinaryMatrix from(const Json& j);
    static Json to(const BinaryMatrix& m);
};

class BinaryMatrix {
public:
    int get(int row, int col) const {
        state_->gets.count("get");
        if (row < 0 || static_cast<std::size_t>(row) >= state_->rows.size() || col < 0 || static_cast<std::size_t>(col) >= state_->rows[static_cast<std::size_t>(row)].size())
            throw std::out_of_range("get(" + std::to_string(row) + ", " + std::to_string(col) + ") is out of range");
        return state_->rows[static_cast<std::size_t>(row)][static_cast<std::size_t>(col)];
    }
    vector<int> dimensions() const {
        return {static_cast<int>(state_->rows.size()), state_->rows.empty() ? 0 : static_cast<int>(state_->rows[0].size())};
    }

private:
    friend struct opengrind::Conv<BinaryMatrix>;
    struct State {
        vector<vector<int>> rows;
        opengrind::kinds::CallLimit gets;
    };
    std::shared_ptr<State> state_ = std::make_shared<State>();
};

inline BinaryMatrix opengrind::Conv<BinaryMatrix>::from(const Json& j) {
    BinaryMatrix m;
    m.state_->rows = Conv<vector<vector<int>>>::from(j);
    m.state_->gets.limit = max_calls(j);
    return m;
}
inline opengrind::Json opengrind::Conv<BinaryMatrix>::to(const BinaryMatrix& m) { return Conv<vector<vector<int>>>::to(m.state_->rows); }
#endif

#ifdef OPENGRIND_KIND_PAGES
class HtmlParser;
template <>
struct opengrind::Conv<HtmlParser> {
    static HtmlParser from(const Json& j);
    static Json to(const HtmlParser& p);
};

// getUrls(url): the links on that page; none for a page the test doesn't list.
class HtmlParser {
public:
    vector<string> getUrls(string url) const {
        state_->calls.count("getUrls");
        auto page = state_->links.find(url);
        return page == state_->links.end() ? vector<string>() : page->second;
    }

private:
    friend struct opengrind::Conv<HtmlParser>;
    struct State {
        std::map<string, vector<string>> links;
        opengrind::kinds::CallLimit calls;
    };
    std::shared_ptr<State> state_ = std::make_shared<State>();
};

inline HtmlParser opengrind::Conv<HtmlParser>::from(const Json& j) {
    if (j.kind != Json::Kind::Object) bad_test_data("pages need an object of url -> links, got " + brief(j));
    HtmlParser p;
    for (const auto& [url, links] : j.fields) p.state_->links[url] = Conv<vector<string>>::from(links);
    p.state_->calls.limit = max_calls(j);
    return p;
}
inline opengrind::Json opengrind::Conv<HtmlParser>::to(const HtmlParser& p) {
    Json out = Json::object();
    for (const auto& [url, links] : p.state_->links) out.set(url, Conv<vector<string>>::to(links));
    return out;
}
#endif

#ifdef OPENGRIND_KIND_READER
class ArrayReader;
template <>
struct opengrind::Conv<ArrayReader> {
    static ArrayReader from(const Json& j);
    static Json to(const ArrayReader& r);
};

// A hidden array of numbers. query takes four increasing indices of a 0/1 array: 4 if the values are all
// equal, 2 if three are, 0 if two and two. compareSub compares the sums of l..r and x..y (inclusive,
// equally long): 1, 0 or -1.
class ArrayReader {
public:
    int length() const { return static_cast<int>(state_->values.size()); }
    int query(int a, int b, int c, int d) const {
        state_->calls.count("query");
        if (!(a < b && b < c && c < d)) throw std::invalid_argument("query needs four different indices in increasing order");
        int ones = at(a) + at(b) + at(c) + at(d);
        return ones == 0 || ones == 4 ? 4 : ones == 2 ? 0 : 2;
    }
    int compareSub(int l, int r, int x, int y) const {
        state_->calls.count("compareSub");
        if (!(l <= r && x <= y && r - l == y - x)) throw std::invalid_argument("compareSub needs two ranges of the same length");
        long long left = 0, right = 0;
        for (int i = l; i <= r; ++i) left += at(i);
        for (int i = x; i <= y; ++i) right += at(i);
        return left > right ? 1 : left < right ? -1 : 0;
    }

private:
    friend struct opengrind::Conv<ArrayReader>;
    int at(int i) const {
        if (i < 0 || static_cast<std::size_t>(i) >= state_->values.size()) throw std::out_of_range("index " + std::to_string(i) + " is out of range");
        return state_->values[static_cast<std::size_t>(i)];
    }
    struct State {
        vector<int> values;
        opengrind::kinds::CallLimit calls;
    };
    std::shared_ptr<State> state_ = std::make_shared<State>();
};

inline ArrayReader opengrind::Conv<ArrayReader>::from(const Json& j) {
    ArrayReader r;
    r.state_->values = Conv<vector<int>>::from(j);
    r.state_->calls.limit = max_calls(j);
    return r;
}
inline opengrind::Json opengrind::Conv<ArrayReader>::to(const ArrayReader& r) { return Conv<vector<int>>::to(r.state_->values); }
#endif

#ifdef OPENGRIND_KIND_SEA
class Sea;
template <>
struct opengrind::Conv<Sea> {
    static Sea from(const Json& j);
    static Json to(const Sea& s);
};

// hasShips(topRight, bottomLeft): whether a ship is inside the rectangle (edges included).
class Sea {
public:
    bool hasShips(const vector<int>& topRight, const vector<int>& bottomLeft) const {
        state_->calls.count("hasShips");
        if (topRight.size() != 2 || bottomLeft.size() != 2) throw std::invalid_argument("hasShips takes two points of [x, y]");
        if (topRight[0] < bottomLeft[0] || topRight[1] < bottomLeft[1])
            throw std::invalid_argument("hasShips needs topRight to be above and to the right of bottomLeft");
        for (const auto& ship : state_->ships)
            if (bottomLeft[0] <= ship[0] && ship[0] <= topRight[0] && bottomLeft[1] <= ship[1] && ship[1] <= topRight[1]) return true;
        return false;
    }

private:
    friend struct opengrind::Conv<Sea>;
    struct State {
        vector<vector<int>> ships;
        opengrind::kinds::CallLimit calls;
    };
    std::shared_ptr<State> state_ = std::make_shared<State>();
};

inline Sea opengrind::Conv<Sea>::from(const Json& j) {
    Sea s;
    s.state_->ships = Conv<vector<vector<int>>>::from(j);
    for (const auto& ship : s.state_->ships)
        if (ship.size() != 2) bad_test_data("a ship is [x, y], got " + brief(j));
    s.state_->calls.limit = max_calls(j);
    return s;
}
inline opengrind::Json opengrind::Conv<Sea>::to(const Sea& s) { return Conv<vector<vector<int>>>::to(s.state_->ships); }
#endif

#ifdef OPENGRIND_KIND_GRIDMASTER
class GridMaster;
template <>
struct opengrind::Conv<GridMaster> {
    static GridMaster from(const Json& j);
    static Json to(const GridMaster& m);
};

// A hidden grid of costs (0 is a wall). canMove(d), move(d) (returns the cost of the cell moved to, or -1
// and stays put when it is a wall or off the grid) and isTarget(); d is 'U', 'D', 'L' or 'R'.
class GridMaster {
public:
    bool canMove(char direction) const {
        state_->calls.count("canMove");
        return next(direction).first >= 0;
    }
    int move(char direction) {
        state_->calls.count("move");
        auto to = next(direction);
        if (to.first < 0) return -1;
        state_->row = to.first;
        state_->col = to.second;
        return state_->grid[static_cast<std::size_t>(to.first)][static_cast<std::size_t>(to.second)];
    }
    bool isTarget() const {
        state_->calls.count("isTarget");
        return state_->row == state_->target_row && state_->col == state_->target_col;
    }

private:
    friend struct opengrind::Conv<GridMaster>;
    // The cell a move would reach, or {-1, -1}.
    std::pair<int, int> next(char direction) const {
        int dr = 0, dc = 0;
        switch (direction) {
            case 'U': dr = -1; break;
            case 'D': dr = 1; break;
            case 'L': dc = -1; break;
            case 'R': dc = 1; break;
            default: throw std::invalid_argument(std::string("direction '") + direction + "' is not one of U, D, L, R");
        }
        int r = state_->row + dr, c = state_->col + dc;
        bool open = r >= 0 && static_cast<std::size_t>(r) < state_->grid.size() && c >= 0 &&
                    static_cast<std::size_t>(c) < state_->grid[static_cast<std::size_t>(r)].size() &&
                    state_->grid[static_cast<std::size_t>(r)][static_cast<std::size_t>(c)] > 0;
        return open ? std::make_pair(r, c) : std::make_pair(-1, -1);
    }
    struct State {
        vector<vector<int>> grid;
        int row = 0, col = 0, target_row = 0, target_col = 0;
        opengrind::kinds::CallLimit calls;
    };
    std::shared_ptr<State> state_ = std::make_shared<State>();
};

inline GridMaster opengrind::Conv<GridMaster>::from(const Json& j) {
    const Json* grid = j.find("grid");
    const Json* start = j.find("start");
    const Json* target = j.find("target");
    if (j.kind != Json::Kind::Object || !grid || !start || !target) bad_test_data("a gridmaster needs \"grid\", \"start\" and \"target\", got " + brief(j));
    GridMaster m;
    m.state_->grid = Conv<vector<vector<int>>>::from(*grid);
    vector<int> from = Conv<vector<int>>::from(*start), to = Conv<vector<int>>::from(*target);
    if (from.size() != 2 || to.size() != 2) bad_test_data("start and target are [row, col], got " + brief(j));
    m.state_->row = from[0];
    m.state_->col = from[1];
    m.state_->target_row = to[0];
    m.state_->target_col = to[1];
    m.state_->calls.limit = max_calls(j);
    return m;
}
inline opengrind::Json opengrind::Conv<GridMaster>::to(const GridMaster& m) { return Conv<vector<vector<int>>>::to(m.state_->grid); }
#endif

#ifdef OPENGRIND_KIND_ROBOT
class Robot;
template <>
struct opengrind::Conv<Robot> {
    static Robot from(const Json& j);
    static Json to(const Robot& r);
};

// A robot facing up on a hidden grid (1 is open, 0 is a wall): move() (false when blocked), turnLeft(),
// turnRight(), clean(). As an answer: whether it cleaned every cell it could reach.
class Robot {
public:
    bool move() {
        state_->calls.count("move");
        int r = state_->row + kSteps[state_->facing][0], c = state_->col + kSteps[state_->facing][1];
        if (!open(r, c)) return false;
        state_->row = r;
        state_->col = c;
        return true;
    }
    void turnLeft() {
        state_->calls.count("turnLeft");
        state_->facing = (state_->facing + 3) % 4;
    }
    void turnRight() {
        state_->calls.count("turnRight");
        state_->facing = (state_->facing + 1) % 4;
    }
    void clean() {
        state_->calls.count("clean");
        state_->cleaned.insert({state_->row, state_->col});
    }

private:
    friend struct opengrind::Conv<Robot>;
    static constexpr int kSteps[4][2] = {{-1, 0}, {0, 1}, {1, 0}, {0, -1}};
    bool open(int r, int c) const {
        return r >= 0 && static_cast<std::size_t>(r) < state_->grid.size() && c >= 0 &&
               static_cast<std::size_t>(c) < state_->grid[static_cast<std::size_t>(r)].size() &&
               state_->grid[static_cast<std::size_t>(r)][static_cast<std::size_t>(c)] == 1;
    }
    bool done() const {
        std::set<std::pair<int, int>> seen{{state_->start_row, state_->start_col}};
        vector<std::pair<int, int>> stack(seen.begin(), seen.end());
        while (!stack.empty()) {
            auto [r, c] = stack.back();
            stack.pop_back();
            for (const auto& step : kSteps)
                if (open(r + step[0], c + step[1]) && seen.insert({r + step[0], c + step[1]}).second) stack.push_back({r + step[0], c + step[1]});
        }
        return std::includes(state_->cleaned.begin(), state_->cleaned.end(), seen.begin(), seen.end());
    }
    struct State {
        vector<vector<int>> grid;
        int row = 0, col = 0, start_row = 0, start_col = 0, facing = 0;
        std::set<std::pair<int, int>> cleaned;
        opengrind::kinds::CallLimit calls;
    };
    std::shared_ptr<State> state_ = std::make_shared<State>();
};

inline Robot opengrind::Conv<Robot>::from(const Json& j) {
    const Json* grid = j.find("grid");
    const Json* row = j.find("row");
    const Json* col = j.find("col");
    if (j.kind != Json::Kind::Object || !grid || !row || !col) bad_test_data("a robot needs \"grid\", \"row\" and \"col\", got " + brief(j));
    Robot r;
    r.state_->grid = Conv<vector<vector<int>>>::from(*grid);
    r.state_->row = r.state_->start_row = Conv<int>::from(*row);
    r.state_->col = r.state_->start_col = Conv<int>::from(*col);
    if (!r.open(r.state_->row, r.state_->col)) bad_test_data("the robot starts on a wall or off the grid");
    r.state_->calls.limit = max_calls(j);
    return r;
}
inline opengrind::Json opengrind::Conv<Robot>::to(const Robot& r) { return Json::of_bool(r.done()); }
#endif

#ifdef OPENGRIND_KIND_READ4
namespace opengrind::kinds {
inline string file_text;
inline std::size_t file_at = 0;
inline CallLimit read4_calls;
[[maybe_unused]] static const bool registered_read4 = register_hidden("read4", [](const Json& value, const Json&) -> std::function<Json()> {
    file_text = Conv<string>::from(value);
    file_at = 0;
    read4_calls = CallLimit{max_calls(value)};
    return [value] { return value; };
});
}  // namespace opengrind::kinds

// Copies the next (up to) four characters of the file into buf4 and returns how many.
int read4(char* buf4) {
    opengrind::kinds::read4_calls.count("read4");
    int n = static_cast<int>(std::min<std::size_t>(4, opengrind::kinds::file_text.size() - opengrind::kinds::file_at));
    for (int i = 0; i < n; ++i) buf4[i] = opengrind::kinds::file_text[opengrind::kinds::file_at + static_cast<std::size_t>(i)];
    opengrind::kinds::file_at += static_cast<std::size_t>(n);
    return n;
}
#endif

#ifdef OPENGRIND_KIND_READBUF
// An output buffer of the test's size, as a `char*`. The call's answer is the text in its first
// `returned` places: they must all have been written, and nothing may be written past the end.
template <>
struct opengrind::Conv<char*> {
    static char* from(const Json& j) {
        long long size = Conv<long long>::from(j);
        if (size < 0 || size > 1000000) bad_test_data("a readbuf holds 0 to 1,000,000 characters, got " + brief(j));
        constexpr std::size_t kGuard = 16;
        std::size_t n = static_cast<std::size_t>(size);
        char* buf = new char[n + kGuard];
        std::fill(buf, buf + n, '\0');
        std::fill(buf + n, buf + n + kGuard, '\x7f');
        answer_hook() = [buf, n, kGuard](const Json& returned) -> Json {
            for (std::size_t i = 0; i < kGuard; ++i)
                if (buf[n + i] != '\x7f') throw std::out_of_range("wrote past the end of buf");
            long long count = Conv<long long>::from(returned);
            if (count < 0 || static_cast<unsigned long long>(count) > n)
                throw std::invalid_argument("returned " + std::to_string(count) + ", but the buffer holds " + std::to_string(n) + " characters");
            for (long long i = 0; i < count; ++i)
                if (buf[i] == '\0') throw std::invalid_argument("returned " + std::to_string(count) + ", but the first " + std::to_string(count) + " places of the buffer were not all written");
            return Json::of_string(std::string(buf, static_cast<std::size_t>(count)));
        };
        return buf;
    }
    static Json to(char* buf) { return Json::of_string(buf ? std::string(buf) : std::string()); }
};
#endif

// ------------------------------------------------------------------ provided globals
//
// Built from a parameter that isn't passed, for each test (or each instance of a design test).

#ifdef OPENGRIND_KIND_BADVERSION
namespace opengrind::kinds {
inline int first_bad = 1;
inline CallLimit bad_version_calls;
[[maybe_unused]] static const bool registered_badversion = register_hidden("badversion", [](const Json& value, const Json&) -> std::function<Json()> {
    first_bad = Conv<int>::from(value);
    bad_version_calls = CallLimit{max_calls(value)};
    return [value] { return value; };
});
}  // namespace opengrind::kinds

bool isBadVersion(int version) {
    opengrind::kinds::bad_version_calls.count("isBadVersion");
    return version >= opengrind::kinds::first_bad;
}
#endif

#ifdef OPENGRIND_KIND_GUESSGAME
namespace opengrind::kinds {
inline int picked = 1;
inline CallLimit guess_calls;
[[maybe_unused]] static const bool registered_guessgame = register_hidden("guessgame", [](const Json& value, const Json&) -> std::function<Json()> {
    picked = Conv<int>::from(value);
    guess_calls = CallLimit{max_calls(value)};
    return [value] { return value; };
});
}  // namespace opengrind::kinds

// -1 if num is higher than the picked number, 1 if lower, 0 if equal.
int guess(int num) {
    opengrind::kinds::guess_calls.count("guess");
    return num > opengrind::kinds::picked ? -1 : num < opengrind::kinds::picked ? 1 : 0;
}
#endif

#ifdef OPENGRIND_KIND_RAND7
namespace opengrind::kinds {
inline std::mt19937_64 rand7_source;
inline CallLimit rand7_calls;
[[maybe_unused]] static const bool registered_rand7 = register_hidden("rand7", [](const Json& value, const Json&) -> std::function<Json()> {
    rand7_source.seed(static_cast<std::uint64_t>(Conv<long long>::from(value)));
    rand7_calls = CallLimit{max_calls(value)};
    return [value] { return value; };
});
}  // namespace opengrind::kinds

// Uniform in 1..7.
int rand7() {
    opengrind::kinds::rand7_calls.count("rand7");
    return std::uniform_int_distribution<int>(1, 7)(opengrind::kinds::rand7_source);
}
#endif
