#include <algorithm>
#include <string>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class OrderedStream {
    int n;
    unordered_map<int, string> stored;
    int returned;  // ids 1 through returned have already gone out

public:
    OrderedStream(int n) : n(n), returned(0) {}

    vector<string> insert(int idKey, string value) {
        stored[idKey] = value;
        vector<string> ready;
        int nextId = returned + 1;
        // Sort every stored pair again on each insert, then walk the ids from the front.
        vector<pair<int, string>> inOrder(stored.begin(), stored.end());
        sort(inOrder.begin(), inOrder.end());
        for (const auto& [key, val] : inOrder) {
            if (key == nextId) {
                ready.push_back(val);
                nextId++;
            } else if (key > nextId) {
                break;
            }
        }
        returned = nextId - 1;
        return ready;
    }
};
