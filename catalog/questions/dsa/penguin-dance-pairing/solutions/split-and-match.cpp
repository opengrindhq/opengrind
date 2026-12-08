#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDancePairs(vector<int>& males, vector<int>& females) {
        vector<int> maleTaller, maleShorter, femaleTaller, femaleShorter;
        for (int m : males) {
            if (m > 0) maleTaller.push_back(m); else maleShorter.push_back(-m);
        }
        for (int f : females) {
            if (f > 0) femaleTaller.push_back(f); else femaleShorter.push_back(-f);
        }
        return matchCount(maleTaller, femaleShorter) + matchCount(femaleTaller, maleShorter);
    }

private:
    int matchCount(vector<int> small, vector<int> big) {
        sort(small.begin(), small.end());
        sort(big.begin(), big.end());
        size_t p = 0;
        for (int x : big) {
            if (p < small.size() && small[p] < x) p++;
        }
        return (int)p;
    }
};
