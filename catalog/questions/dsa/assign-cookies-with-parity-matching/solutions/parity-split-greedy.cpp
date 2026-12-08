#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxMatched(vector<int>& g, vector<int>& s) {
        int total = 0;
        for (int parity = 0; parity < 2; parity++) {
            vector<int> kids, cookies;
            for (int x : g) if (x % 2 == parity) kids.push_back(x);
            for (int x : s) if (x % 2 == parity) cookies.push_back(x);
            sort(kids.begin(), kids.end());
            sort(cookies.begin(), cookies.end());
            size_t i = 0;
            for (int cookie : cookies)
                if (i < kids.size() && cookie >= kids[i]) i++;
            total += (int)i;
        }
        return total;
    }
};
