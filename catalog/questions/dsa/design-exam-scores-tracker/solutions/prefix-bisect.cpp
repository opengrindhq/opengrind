#include <algorithm>
#include <vector>
using namespace std;

class ExamTracker {
public:
    ExamTracker() : prefix(1, 0) {}

    void record(int time, int score) {
        times.push_back(time);
        prefix.push_back(prefix.back() + score);
    }

    int totalScore(int startTime, int endTime) {
        int lo = lower_bound(times.begin(), times.end(), startTime) - times.begin();
        int hi = upper_bound(times.begin(), times.end(), endTime) - times.begin();
        return prefix[hi] - prefix[lo];
    }

private:
    vector<int> times;
    vector<int> prefix;
};
