#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> rangeMin(vector<int>& finish_times, vector<vector<int>>& queries) {
        vector<int> answers;
        for (auto& query : queries) {
            int left = query[0], right = query[1];
            int best = finish_times[left];
            for (int i = left; i <= right; i++) best = min(best, finish_times[i]);
            answers.push_back(best);
        }
        return answers;
    }
};
