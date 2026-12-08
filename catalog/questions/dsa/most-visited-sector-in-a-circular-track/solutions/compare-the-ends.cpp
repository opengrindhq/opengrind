#include <vector>
using namespace std;

class Solution {
public:
    vector<int> mostVisited(int n, vector<int>& rounds) {
        int start = rounds.front(), end = rounds.back();
        vector<int> result;
        if (start <= end) {
            for (int s = start; s <= end; s++) result.push_back(s);
            return result;
        }
        for (int s = 1; s <= end; s++) result.push_back(s);
        for (int s = start; s <= n; s++) result.push_back(s);
        return result;
    }
};
