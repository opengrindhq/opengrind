#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxGcdAfterReplace(vector<vector<int>>& arrays, vector<int>& bounds) {
        vector<int> answers;
        for (size_t t = 0; t < arrays.size(); t++) {
            vector<int>& a = arrays[t];
            int m = bounds[t];
            int n = (int)a.size();
            if (n == 1) {
                answers.push_back(max(a[0], m));
                continue;
            }
            int whole = 0, hi = 0;
            for (int x : a) {
                whole = gcd(whole, x);
                hi = max(hi, x);
            }
            vector<int> freq(hi + 1, 0);
            for (int x : a) freq[x]++;
            int top = min(m, hi);
            int need = n - 1;
            int best = whole;
            for (int d = top; d > whole; d--) {
                int hits = 0;
                for (int k = d; k <= hi; k += d) hits += freq[k];
                if (hits >= need) {
                    best = d;
                    break;
                }
            }
            answers.push_back(best);
        }
        return answers;
    }
};
