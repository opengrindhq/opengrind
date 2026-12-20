class LRUCache {
    int capacity;
    vector<pair<int, int>> pairs;  // (key, value), least recent first

public:
    LRUCache(int capacity) : capacity(capacity) {}

    int get(int key) {
        for (size_t i = 0; i < pairs.size(); i++) {
            int k = pairs[i].first, v = pairs[i].second;
            if (k == key) {
                pairs.erase(pairs.begin() + i);
                pairs.push_back({k, v});
                return v;
            }
        }
        return -1;
    }

    void put(int key, int value) {
        bool found = false;
        for (size_t i = 0; i < pairs.size(); i++) {
            if (pairs[i].first == key) {
                pairs.erase(pairs.begin() + i);
                found = true;
                break;
            }
        }
        if (!found && (int)pairs.size() == capacity) {
            pair<int, int> oldest = pairs.front();
            pairs.erase(pairs.begin());
        }
        pairs.push_back({key, value});
    }
};
