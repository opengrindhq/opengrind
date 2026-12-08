#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> beautifulIndices(string s, string a, string b, int k) {
        int n = s.size();
        const int FAR = 1000000000;
        vector<int> gap(n, FAR);
        int last = -FAR;
        for (int j = 0; j < n; j++) {
            if (s.compare(j, b.size(), b) == 0) last = j;
            gap[j] = j - last;
        }
        int next = FAR;
        for (int j = n - 1; j >= 0; j--) {
            if (s.compare(j, b.size(), b) == 0) next = j;
            gap[j] = min(gap[j], next - j);
        }
        vector<int> answer;
        for (int i = 0; i + (int)a.size() <= n; i++) {
            if (gap[i] <= k && s.compare(i, a.size(), a) == 0) answer.push_back(i);
        }
        return answer;
    }
};
