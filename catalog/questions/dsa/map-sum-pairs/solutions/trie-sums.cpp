#include <map>
#include <string>
using namespace std;

class MapSum {
    struct Node {
        map<char, Node*> next;
        int total = 0;  // the sum of every value stored at or below this node
    };
    Node* root;
    map<string, int> values;  // the value each full key holds right now

public:
    MapSum() : root(new Node()) {}

    void insert(string key, int val) {
        int delta = val - (values.count(key) ? values[key] : 0);
        values[key] = val;
        Node* node = root;
        node->total += delta;
        for (char ch : key) {
            if (!node->next.count(ch)) node->next[ch] = new Node();
            node = node->next[ch];
            node->total += delta;
        }
    }

    int sum(string prefix) {
        Node* node = root;
        for (char ch : prefix) {
            auto it = node->next.find(ch);
            if (it == node->next.end()) return 0;
            node = it->second;
        }
        return node->total;
    }
};
