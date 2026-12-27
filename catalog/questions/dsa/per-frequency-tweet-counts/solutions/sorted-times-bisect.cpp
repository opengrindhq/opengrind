#include <algorithm>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class TweetCounts {
    unordered_map<string, vector<int>> times;  // each name's post times, kept in order

    // Index of the first time that is at least target.
    static int lowerBound(const vector<int>& list, long long target) {
        return (int)(lower_bound(list.begin(), list.end(), target) - list.begin());
    }

public:
    TweetCounts() {}

    void recordTweet(string tweetName, int time) {
        vector<int>& list = times[tweetName];
        int place = lowerBound(list, time);  // how many times are earlier
        list.insert(list.begin() + place, time);
    }

    vector<int> getTweetCountsPerFrequency(string freq, string tweetName, int startTime, int endTime) {
        long long size = freq == "minute" ? 60 : freq == "hour" ? 3600 : 86400;
        static const vector<int> none;
        auto it = times.find(tweetName);
        const vector<int>& list = it == times.end() ? none : it->second;
        vector<int> counts;
        for (long long chunkStart = startTime; chunkStart <= endTime; chunkStart += size) {
            long long chunkEnd = min(chunkStart + size - 1, (long long)endTime);
            int first = lowerBound(list, chunkStart);    // the first time in the chunk or later
            int after = lowerBound(list, chunkEnd + 1);  // the first time after the chunk
            int count = after - first;
            counts.push_back(count);
        }
        return counts;
    }
};
