#include <unordered_map>
#include <unordered_set>
#include <utility>
#include <vector>
using namespace std;

class Microblog {
    // (post id, author) in publishing order
    vector<pair<int, int>> history;
    // user id -> set of followed user ids
    unordered_map<int, unordered_set<int>> follows;

public:
    Microblog() {}

    void publishPost(int userId, int postId) {
        history.push_back(make_pair(postId, userId));
    }

    vector<int> getFeed(int userId) {
        unordered_set<int> wanted = follows[userId];
        wanted.insert(userId);
        vector<int> feed;
        for (int i = (int)history.size() - 1; i >= 0; i--) {  // from the newest post back
            int postId = history[i].first, author = history[i].second;
            if (wanted.count(author)) {
                feed.push_back(postId);
                if (feed.size() == 10) break;
            }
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
