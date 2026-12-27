#include <utility>
#include <vector>
using namespace std;

class ExamTracker {
public:
    ExamTracker() {}

    void record(int time, int score) {
        records.push_back({time, score});
    }

    int totalScore(int startTime, int endTime) {
        int total = 0;
        for (const auto& [time, score] : records) {
            if (startTime <= time && time <= endTime) total += score;
        }
        return total;
    }

private:
    vector<pair<int, int>> records;
};
