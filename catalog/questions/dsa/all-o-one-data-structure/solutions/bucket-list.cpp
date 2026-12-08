#include <string>
#include <unordered_map>
#include <unordered_set>
using namespace std;

class AllOne {
    struct Bucket {
        int count;
        unordered_set<string> keys;
        Bucket* prev = nullptr;
        Bucket* next = nullptr;
        explicit Bucket(int c) : count(c) {}
    };

    // Buckets run in ascending count order, between two sentinels.
    Bucket* head;
    Bucket* tail;
    unordered_map<string, Bucket*> where;  // key -> the bucket holding it

    Bucket* linkAfter(Bucket* prev, int count) {
        Bucket* node = new Bucket(count);
        node->prev = prev;
        node->next = prev->next;
        prev->next->prev = node;
        prev->next = node;
        return node;
    }

    void unlink(Bucket* node) {
        node->prev->next = node->next;
        node->next->prev = node->prev;
        delete node;
    }

public:
    AllOne() {
        head = new Bucket(0);
        tail = new Bucket(-1);
        head->next = tail;
        tail->prev = head;
    }

    void inc(string key) {
        auto found = where.find(key);
        Bucket* node = found == where.end() ? head : found->second;
        Bucket* target = node->next;
        if (target->count != node->count + 1) {
            target = linkAfter(node, node->count + 1);
        }
        target->keys.insert(key);
        where[key] = target;
        if (node != head) {
            node->keys.erase(key);
            if (node->keys.empty()) unlink(node);
        }
    }

    void dec(string key) {
        Bucket* node = where[key];
        if (node->count == 1) {
            where.erase(key);
        } else {
            Bucket* target = node->prev;
            if (target->count != node->count - 1) {
                target = linkAfter(target, node->count - 1);
            }
            target->keys.insert(key);
            where[key] = target;
        }
        node->keys.erase(key);
        if (node->keys.empty()) unlink(node);
    }

    string getMaxKey() {
        Bucket* node = tail->prev;
        return node == head ? "" : *node->keys.begin();
    }

    string getMinKey() {
        Bucket* node = head->next;
        return node == tail ? "" : *node->keys.begin();
    }
};
