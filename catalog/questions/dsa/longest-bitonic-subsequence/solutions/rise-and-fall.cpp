#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestBitonicSubsequence(vector<int>& arr) {
        int n = arr.size();
        vector<int> rise(n, 1); // longest strictly rising run ending at each element
        for (int end = 0; end < n; end++)
            for (int j = 0; j < end; j++)
                if (arr[j] < arr[end]) rise[end] = max(rise[end], rise[j] + 1);
        vector<int> fall(n, 1); // longest strictly falling run starting at each element
        for (int start = n - 1; start >= 0; start--)
            for (int j = start + 1; j < n; j++)
                if (arr[j] < arr[start]) fall[start] = max(fall[start], fall[j] + 1);
        int best = 0;
        for (int top = 0; top < n; top++) {
            int length = rise[top] + fall[top] - 1; // the top is counted in both runs
            best = max(best, length);
        }
        return best;
    }
};
