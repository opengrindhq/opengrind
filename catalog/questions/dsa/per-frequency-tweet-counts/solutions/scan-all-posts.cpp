#include <algorithm>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class TweetCounts {
    vector<pair<string, int>> posts;  // (tweet name, time) in the order they were recorded

public:
    TweetCounts() {}

    void recordTweet(string tweetName, int time) {
        posts.push_back({tweetName, time});
    }

    vector<int> getTweetCountsPerFrequency(string freq, string tweetName, int startTime, int endTime) {
        long long size = freq == "minute" ? 60 : freq == "hour" ? 3600 : 86400;
        vector<int> counts;
        for (long long chunkStart = startTime; chunkStart <= endTime; chunkStart += size) {
            long long chunkEnd = min(chunkStart + size - 1, (long long)endTime);
            vector<int> inside;
            for (const auto& [name, t] : posts) {
                if (name == tweetName && chunkStart <= t && t <= chunkEnd) inside.push_back(t);
            }
            counts.push_back((int)inside.size());
        }
        return counts;
    }
};
