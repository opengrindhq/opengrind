#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int longestBitonicSubsequence(vector<int>& arr) {
        int n = arr.size();
        vector<int> rise(n, 1), fall(n, 1);
        for (int i = 0; i < n; i++)
            for (int j = 0; j < i; j++)
                if (arr[j] < arr[i]) rise[i] = max(rise[i], rise[j] + 1);
        for (int i = n - 1; i >= 0; i--)
            for (int j = i + 1; j < n; j++)
                if (arr[j] < arr[i]) fall[i] = max(fall[i], fall[j] + 1);
        int best = 0;
        for (int i = 0; i < n; i++) best = max(best, rise[i] + fall[i] - 1);
        return best;
    }
};
