#include <vector>
using namespace std;

class ExamTracker {
public:
    // prefix[k] is the total of the first k scores.
    ExamTracker() : prefix(1, 0) {}

    void record(int time, int score) {
        times.push_back(time);
        prefix.push_back(prefix.back() + score);
    }

    int totalScore(int startTime, int endTime) {
        int lo = firstAtLeast(startTime);
        // Times are integers, so the first one after endTime is the first at endTime + 1 or later.
        int hi = firstAtLeast(endTime + 1);
        return prefix[hi] - prefix[lo];
    }

private:
    vector<int> times;
    vector<int> prefix;

    int firstAtLeast(int value) {
        // Records before left are too early. Records from right on are at value or later.
        int left = 0, right = times.size();
        while (left < right) {
            int mid = left + (right - left) / 2;
            if (times[mid] < value) left = mid + 1;
            else right = mid;
        }
        return left;
    }
};
