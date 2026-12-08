#include <algorithm>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class TweetCounts {
    unordered_map<string, vector<int>> times;  // each name's post times, kept in order

    static int countBelow(const vector<int>& v, long long target) {
        // Index of the first time that is at least target.
        return (int)(lower_bound(v.begin(), v.end(), target) - v.begin());
    }

public:
    TweetCounts() {}

    void recordTweet(string tweetName, int time) {
        vector<int>& v = times[tweetName];
        v.insert(v.begin() + countBelow(v, time), time);
    }

    vector<int> getTweetCountsPerFrequency(string freq, string tweetName, int startTime, int endTime) {
        long long size = freq == "minute" ? 60 : freq == "hour" ? 3600 : 86400;
        static const vector<int> none;
        auto it = times.find(tweetName);
        const vector<int>& v = it == times.end() ? none : it->second;
        vector<int> counts;
        for (long long s = startTime; s <= endTime; s += size) {
            long long e = min(s + size - 1, (long long)endTime);
            counts.push_back(countBelow(v, e + 1) - countBelow(v, s));
        }
        return counts;
    }
};
