#include <cstdlib>
#include <vector>
using namespace std;

class Skiplist {
    static const int MAX_LEVEL = 16;

    struct Node {
        int val;
        vector<Node*> next;  // next[i] is the following node on list i
        Node(int v, int level) : val(v), next(level, nullptr) {}
    };

    Node* head;

    // For each list, the last node whose value is below num.
    vector<Node*> predecessors(int num) {
        vector<Node*> update(MAX_LEVEL, head);
        Node* node = head;
        for (int lvl = MAX_LEVEL - 1; lvl >= 0; lvl--) {
            while (node->next[lvl] && node->next[lvl]->val < num) node = node->next[lvl];
            update[lvl] = node;
        }
        return update;
    }

public:
    Skiplist() : head(new Node(-1, MAX_LEVEL)) {}

    bool search(int target) {
        Node* at = head;
        for (int lvl = MAX_LEVEL - 1; lvl >= 0; lvl--) {
            while (at->next[lvl] && at->next[lvl]->val < target) at = at->next[lvl];
        }
        Node* found = at->next[0];  // the first value that is not below target
        return found && found->val == target;
    }

    void add(int num) {
        vector<Node*> update = predecessors(num);
        int level = 1;
        while (level < MAX_LEVEL && rand() % 2) level++;
        Node* node = new Node(num, level);
        for (int lvl = 0; lvl < level; lvl++) {
            node->next[lvl] = update[lvl]->next[lvl];
            update[lvl]->next[lvl] = node;
        }
    }

    bool erase(int num) {
        vector<Node*> update = predecessors(num);
        Node* target = update[0]->next[0];
        if (!target || target->val != num) return false;
        for (int lvl = 0; lvl < MAX_LEVEL; lvl++) {
            if (update[lvl]->next[lvl] == target) update[lvl]->next[lvl] = target->next[lvl];
        }
        delete target;
        return true;
    }
};
