#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int removeBoxes(vector<int>& boxes) {
        return bestFrom(boxes);
    }

private:
    // The highest score for a row that still stands.
    int bestFrom(const vector<int>& row) {
        int best = 0;
        for (int i = 0; i < (int)row.size(); i++) {
            for (int j = i; j < (int)row.size(); j++) {
                if (row[j] != row[i]) break;
                int size = j - i + 1;
                int score = size * size;
                vector<int> left(row.begin(), row.begin() + i);
                left.insert(left.end(), row.begin() + j + 1, row.end());
                int rest = bestFrom(left);
                best = max(best, score + rest);
            }
        }
        return best;
    }
};
