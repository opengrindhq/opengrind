#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int getLengthOfOptimalCompression(string s, int k) {
        int n = s.size();
        int best = encoded(s);
        for (int removed = 1; removed <= min(k, n); removed++) {
            // drop holds the positions to delete, in increasing order.
            vector<int> drop(removed);
            for (int p = 0; p < removed; p++) drop[p] = p;
            do {
                string t;
                int next = 0;
                for (int idx = 0; idx < n; idx++) {
                    if (next < removed && drop[next] == idx) next++;
                    else t += s[idx];
                }
                int length = encoded(t);
                best = min(best, length);
            } while (advance(drop, n));
        }
        return best;
    }

private:
    static int encoded(const string& t) {
        int size = 0, i = 0, m = t.size();
        while (i < m) {
            int j = i;
            while (j < m && t[j] == t[i]) j++;
            size += j - i == 1 ? 1 : 1 + (int)to_string(j - i).size();
            i = j;
        }
        return size;
    }

    // Moves drop on to the next set of positions of the same size. False when there is none.
    static bool advance(vector<int>& drop, int n) {
        int size = drop.size(), p = size - 1;
        while (p >= 0 && drop[p] == n - size + p) p--;
        if (p < 0) return false;
        drop[p]++;
        for (int q = p + 1; q < size; q++) drop[q] = drop[q - 1] + 1;
        return true;
    }
};
