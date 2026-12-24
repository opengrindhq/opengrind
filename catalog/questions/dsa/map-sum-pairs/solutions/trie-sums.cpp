#include <map>
#include <string>
#include <unordered_map>
using namespace std;

class MapSum {
    struct Node {
        map<char, Node*> next;
        int total = 0;  // the sum of every value stored at or below this node
    };
    Node* root;
    unordered_map<string, int> values;  // the value each full key holds right now

public:
    MapSum() : root(new Node()) {}

    void insert(string key, int val) {
        int old = values.count(key) ? values[key] : 0;
        int change = val - old;  // an overwrite adds only the difference
        values[key] = val;
        Node* node = root;
        node->total += change;  // the root is on every key's path
        for (char ch : key) {
            if (!node->next.count(ch)) node->next[ch] = new Node();
            node = node->next[ch];
            int before = node->total;
            int total = before + change;
            node->total = total;
        }
    }

    int sum(string prefix) {
        Node* node = root;
        for (char ch : prefix) {
            if (!node->next.count(ch)) return 0;  // no key goes this way
            node = node->next[ch];
        }
        return node->total;
    }
};
