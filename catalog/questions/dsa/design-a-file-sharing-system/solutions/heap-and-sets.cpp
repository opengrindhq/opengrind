#include <functional>
#include <map>
#include <queue>
#include <set>
#include <vector>
using namespace std;

class FileSharing {
    int nextId;
    priority_queue<int, vector<int>, greater<int>> freeIds;
    map<int, set<int>> owned;
    map<int, set<int>> owners;

public:
    FileSharing(int m) : nextId(1) {}

    int join(vector<int>& ownedChunks) {
        int userId;
        if (freeIds.empty()) {
            userId = nextId++;
        } else {
            userId = freeIds.top();
            freeIds.pop();
        }
        for (int chunk : ownedChunks) {
            owned[userId].insert(chunk);
            owners[chunk].insert(userId);
        }
        return userId;
    }

    void leave(int userId) {
        for (int chunk : owned[userId]) {
            owners[chunk].erase(userId);
        }
        owned.erase(userId);
        freeIds.push(userId);
    }

    vector<int> request(int userId, int chunkId) {
        vector<int> holders;
        auto it = owners.find(chunkId);
        if (it != owners.end()) {
            holders.assign(it->second.begin(), it->second.end());
        }
        if (!holders.empty()) {
            owned[userId].insert(chunkId);
            owners[chunkId].insert(userId);
        }
        return holders;
    }
};
