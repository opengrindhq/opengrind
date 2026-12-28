#include <algorithm>
#include <string>
#include <vector>
using namespace std;

string reversedCopy(string s) {
    reverse(s.begin(), s.end());
    return s;
}

string largerForm(const string& s) {
    string r = reversedCopy(s);
    return s >= r ? s : r;
}

class Solution {
public:
    string splitLoopMax(vector<string>& strings) {
        string best = "";
        int n = strings.size();
        for (int dir = 0; dir < 2; dir++) {
            vector<string> seq(n);
            for (int k = 0; k < n; k++) seq[k] = dir == 0 ? strings[k] : strings[n - 1 - k];
            vector<string> pieces(n);
            for (int k = 0; k < n; k++) pieces[k] = largerForm(seq[k]);
            for (int i = 0; i < n; i++) {
                string middle;
                for (int k = 1; k < n; k++) middle += pieces[(i + k) % n];
                string options[2] = {seq[i], reversedCopy(seq[i])};
                string top = "";  // the largest line with the cut in piece i
                for (const string& t : options) {
                    for (int j = 0; j <= (int)t.size(); j++) {
                        string cand = t.substr(j) + middle + t.substr(0, j);
                        if (cand > top) top = cand;
                    }
                }
                if (top > best) best = top;
            }
        }
        return best;
    }
};
