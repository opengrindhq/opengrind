#include <algorithm>
#include <numeric>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> shortestUniquePrefix(vector<string>& words) {
        int n = words.size();
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return words[a] < words[b]; });
        vector<string> result(n);
        for (int pos = 0; pos < n; pos++) {
            int i = order[pos];
            int shared = 0;
            if (pos > 0) shared = max(shared, sharedLength(words[order[pos - 1]], words[i]));
            if (pos + 1 < n) shared = max(shared, sharedLength(words[i], words[order[pos + 1]]));
            result[i] = words[i].substr(0, shared + 1);
        }
        return result;
    }

private:
    static int sharedLength(const string& a, const string& b) {
        int k = 0;
        while (k < (int)a.size() && k < (int)b.size() && a[k] == b[k]) k++;
        return k;
    }
};
