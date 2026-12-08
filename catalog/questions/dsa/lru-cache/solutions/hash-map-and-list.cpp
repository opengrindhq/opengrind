#include <unordered_map>
using namespace std;

class LRUCache {
    struct CacheNode {
        int key, value;
        CacheNode *prev, *next;
        CacheNode(int k, int v) : key(k), value(v), prev(nullptr), next(nullptr) {}
    };

    int capacity;
    unordered_map<int, CacheNode*> nodes;
    CacheNode* head;  // sentinel before the most recent node
    CacheNode* tail;  // sentinel after the least recent node

    void unlink(CacheNode* node) {
        node->prev->next = node->next;
        node->next->prev = node->prev;
    }

    void pushFront(CacheNode* node) {
        node->prev = head;
        node->next = head->next;
        head->next->prev = node;
        head->next = node;
    }

public:
    LRUCache(int capacity) : capacity(capacity) {
        head = new CacheNode(0, 0);
        tail = new CacheNode(0, 0);
        head->next = tail;
        tail->prev = head;
    }

    int get(int key) {
        auto it = nodes.find(key);
        if (it == nodes.end()) return -1;
        CacheNode* node = it->second;
        unlink(node);
        pushFront(node);
        return node->value;
    }

    void put(int key, int value) {
        auto it = nodes.find(key);
        if (it != nodes.end()) {
            CacheNode* node = it->second;
            node->value = value;
            unlink(node);
            pushFront(node);
            return;
        }
        if ((int)nodes.size() == capacity) {
            CacheNode* oldest = tail->prev;
            unlink(oldest);
            nodes.erase(oldest->key);
            delete oldest;
        }
        CacheNode* node = new CacheNode(key, value);
        nodes[key] = node;
        pushFront(node);
    }
};
