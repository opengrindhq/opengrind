#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> subarrayMedians(vector<int>& arr, vector<int>& starts, vector<int>& ends) {
        vector<int> answers;
        for (size_t q = 0; q < starts.size(); q++) {
            int start = starts[q], end = ends[q];
            vector<int> part(arr.begin() + (start - 1), arr.begin() + end);
            sort(part.begin(), part.end());
            int k = ((int)part.size() + 1) / 2;
            int median = part[k - 1];
            answers.push_back(median);
        }
        return answers;
    }
};
