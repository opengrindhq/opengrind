#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfWeakCharacters(vector<vector<int>>& properties) {
        // Attack ascending; for equal attacks, defense descending.
        vector<vector<int>> ordered = properties;
        sort(ordered.begin(), ordered.end(), [](const vector<int>& p, const vector<int>& q) {
            return p[0] != q[0] ? p[0] < q[0] : p[1] > q[1];
        });
        int weak = 0;
        int bestDefense = 0; // the highest defense among the characters already passed
        for (int i = (int)ordered.size() - 1; i >= 0; i--) {
            int defense = ordered[i][1];
            if (defense < bestDefense) weak++;
            bestDefense = max(bestDefense, defense);
        }
        return weak;
    }
};
