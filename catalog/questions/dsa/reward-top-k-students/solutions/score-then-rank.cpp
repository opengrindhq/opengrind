#include <algorithm>
#include <sstream>
#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> topStudents(vector<string>& positive_feedback, vector<string>& negative_feedback,
                            vector<string>& report, vector<int>& student_id, int k) {
        unordered_set<string> good(positive_feedback.begin(), positive_feedback.end());
        unordered_set<string> bad(negative_feedback.begin(), negative_feedback.end());
        unordered_map<int, int> points;
        for (size_t i = 0; i < report.size(); i++) {
            istringstream words(report[i]);
            int score = 0;
            string word;
            while (words >> word) {
                if (good.count(word)) {
                    score += 3;
                } else if (bad.count(word)) {
                    score -= 1;
                }
            }
            points[student_id[i]] = score;
        }
        vector<int> ranked = student_id;
        sort(ranked.begin(), ranked.end(), [&](int a, int b) {
            if (points[a] != points[b]) return points[a] > points[b];
            return a < b;
        });
        vector<int> top(ranked.begin(), ranked.begin() + k);
        return top;
    }
};
