#include <algorithm>
#include <map>
#include <set>
#include <utility>
#include <vector>
using namespace std;

class Microblog {
    int clock_ = 0;
    // user id -> (clock, post id) pairs, oldest first
    map<int, vector<pair<int, int>>> posts;
    map<int, set<int>> follows;

public:
    Microblog() {}

    void publishPost(int userId, int postId) {
        posts[userId].push_back(make_pair(++clock_, postId));
    }

    vector<int> getFeed(int userId) {
        set<int> sources = follows[userId];
        sources.insert(userId);
        vector<pair<int, int>> candidates;
        for (int source : sources) {
            auto it = posts.find(source);
            if (it == posts.end()) continue;
            const vector<pair<int, int>>& own = it->second;
            size_t from = own.size() > 10 ? own.size() - 10 : 0;
            candidates.insert(candidates.end(), own.begin() + from, own.end());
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
