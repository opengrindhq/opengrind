#include <algorithm>
#include <unordered_map>
#include <unordered_set>
#include <utility>
#include <vector>
using namespace std;

class Microblog {
    int clock = 0;
    // user id -> (clock, post id) pairs, oldest first
    unordered_map<int, vector<pair<int, int>>> posts;
    // user id -> set of followed user ids
    unordered_map<int, unordered_set<int>> follows;

public:
    Microblog() {}

    void publishPost(int userId, int postId) {
        clock++;
        posts[userId].push_back(make_pair(clock, postId));
    }

    vector<int> getFeed(int userId) {
        unordered_set<int> sources = follows[userId];
        sources.insert(userId);
        vector<pair<int, int>> candidates;
        for (int source : sources) {
            const vector<pair<int, int>>& own = posts[source];
            int start = max(0, (int)own.size() - 10);  // nothing before an account's last ten can be shown
            candidates.insert(candidates.end(), own.begin() + start, own.end());
        }
        sort(candidates.rbegin(), candidates.rend());
        vector<int> feed;
        for (size_t i = 0; i < candidates.size() && i < 10; i++) {
            feed.push_back(candidates[i].second);
        }
        return feed;
    }

    void follow(int followerId, int followeeId) {
        follows[followerId].insert(followeeId);
    }

    void unfollow(int followerId, int followeeId) {
        follows[followerId].erase(followeeId);
    }
};
