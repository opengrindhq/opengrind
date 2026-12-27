#include <algorithm>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class FileSharing {
    unordered_map<int, unordered_set<int>> owned;  // user ID -> the chunks that user owns

public:
    FileSharing(int m) {}

    int join(vector<int>& ownedChunks) {
        int userId = 1;
        while (owned.count(userId)) {
            userId++;
        }
        owned[userId] = unordered_set<int>(ownedChunks.begin(), ownedChunks.end());
        return userId;
    }

    void leave(int userId) {
        owned.erase(userId);
    }

    vector<int> request(int userId, int chunkId) {
        // Read the owners before adding the user who asks.
        vector<int> holders;
        for (auto& [user, chunks] : owned) {
            if (chunks.count(chunkId)) {
                holders.push_back(user);
            }
        }
        sort(holders.begin(), holders.end());
        if (!holders.empty()) {
            owned[userId].insert(chunkId);
        }
        return holders;
    }
};
