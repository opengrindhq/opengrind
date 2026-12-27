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
        vector<string> ordered;
        for (int i : order) ordered.push_back(words[i]);
        vector<string> result(n);
        for (int pos = 0; pos < n; pos++) {
            const string& word = ordered[pos];
            int before = pos > 0 ? sharedLength(ordered[pos - 1], word) : 0;
            int after = pos + 1 < n ? sharedLength(word, ordered[pos + 1]) : 0;
            int longest = max(before, after);
            int i = order[pos];
            result[i] = word.substr(0, longest + 1);
        }
        return result;
    }

private:
    static int sharedLength(const string& a, const string& b) {
        int length = 0;
        while (length < (int)a.size() && length < (int)b.size() && a[length] == b[length]) length++;
        return length;
    }
};
