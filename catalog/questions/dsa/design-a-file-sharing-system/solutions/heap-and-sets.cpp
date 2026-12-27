#include <functional>
#include <map>
#include <queue>
#include <set>
#include <vector>
using namespace std;

class FileSharing {
    int nextId;  // smallest ID never given out
    // IDs given back and not yet reused, smallest on top.
    priority_queue<int, vector<int>, greater<int>> freeIds;
    map<int, set<int>> owned;   // user ID -> the chunks that user owns
    map<int, set<int>> owners;  // chunk -> the users who own it, the same facts the other way round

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
        set<int>& givenUp = owned[userId];
        for (int chunk : givenUp) {
            owners[chunk].erase(userId);
        }
        owned.erase(userId);
        freeIds.push(userId);
    }

    vector<int> request(int userId, int chunkId) {
        // Read the owners before adding the user who asks.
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
