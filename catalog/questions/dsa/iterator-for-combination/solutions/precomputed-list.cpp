#include <string>
#include <vector>
using namespace std;

class CombinationIterator {
public:
    CombinationIterator(string characters, int combinationLength) {
        int n = characters.size(), k = combinationLength;
        vector<int> picks(k);
        for (int i = 0; i < k; i++) picks[i] = i;
        while (true) {
            string s;
            for (int p : picks) s += characters[p];
            combos.push_back(s);
            // Find the rightmost pick that can still move one place right.
            int i = k - 1;
            while (i >= 0 && picks[i] == n - k + i) i--;
            if (i < 0) break;
            picks[i]++;
            for (int j = i + 1; j < k; j++) picks[j] = picks[j - 1] + 1;
        }
    }

    string next() { return combos[pos++]; }

    bool hasNext() { return pos < combos.size(); }

private:
    vector<string> combos;
    size_t pos = 0;
};
