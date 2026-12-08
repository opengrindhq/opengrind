#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> beautifulIndices(string s, string a, string b, int k) {
        vector<int> startsA = findAll(s, a);
        vector<int> startsB = findAll(s, b);
        vector<int> result;
        size_t lo = 0;
        for (int i : startsA) {
            while (lo < startsB.size() && startsB[lo] < i - k) lo++;
            if (lo < startsB.size() && startsB[lo] <= i + k) result.push_back(i);
        }
        return result;
    }

private:
    vector<int> findAll(const string& text, const string& pat) {
        int m = pat.size();
        vector<int> pi(m, 0);
        for (int q = 1, k = 0; q < m; q++) {
            while (k > 0 && pat[q] != pat[k]) k = pi[k - 1];
            if (pat[q] == pat[k]) k++;
            pi[q] = k;
        }
        vector<int> found;
        int k = 0;
        for (int pos = 0; pos < (int)text.size(); pos++) {
            while (k > 0 && text[pos] != pat[k]) k = pi[k - 1];
            if (text[pos] == pat[k]) k++;
            if (k == m) {
                found.push_back(pos - m + 1);
                k = pi[k - 1];
            }
        }
        return found;
    }
};
