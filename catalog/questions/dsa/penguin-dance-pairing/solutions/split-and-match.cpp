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

        sort(maleTaller.begin(), maleTaller.end());
        sort(maleShorter.begin(), maleShorter.end());
        sort(femaleTaller.begin(), femaleTaller.end());
        sort(femaleShorter.begin(), femaleShorter.end());
        return countPairs(maleTaller, femaleShorter) + countPairs(femaleTaller, maleShorter);
    }

private:
    // Both lists are sorted. p is the shortest one still waiting in small.
    int countPairs(const vector<int>& small, const vector<int>& big) {
        int p = 0;
        for (int tall : big) {
            if (p < (int)small.size()) {
                int shortest = small[p];
                if (shortest < tall) p++;
            }
        }
        return p;
    }
};
