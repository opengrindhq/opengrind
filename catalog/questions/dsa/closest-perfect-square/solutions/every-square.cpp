#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> closestSquares(vector<int>& numbers) {
        vector<vector<int>> result;
        for (int n : numbers) {
            long long root = 0;
            long long square = 0;
            long long bestRoot = 0;
            long long bestGap = n;
            while (square < n) {
                root++;
                square = root * root;
                long long gap = llabs(n - square);
                if (gap < bestGap) {
                    bestRoot = root;
                    bestGap = gap;
                }
            }
            result.push_back({(int)(bestRoot * bestRoot), (int)bestGap});
        }
        return result;
    }
};
