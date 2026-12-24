#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    int hIndex(vector<int>& citations) {
        vector<int> ranked(citations);
        sort(ranked.begin(), ranked.end(), greater<int>());
        int h = 0;
        for (int position = 1; position <= (int)ranked.size(); position++) {
            int count = ranked[position - 1];
            if (count >= position) h = position;
        }
        return h;
    }
};
