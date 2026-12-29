#include <algorithm>
#include <deque>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minPieces(string s, int frame) {
        int n = s.size();
        const int INF = 1000000000;
        vector<int> best(n + 1, INF); // best[i]: the fewest pieces that cover the first i characters
        best[0] = 0;
        deque<int> waiting; // allowed starts still worth using, fewest pieces at the front
        int latest = -1;    // the latest allowed start: where the last equal pair begins
        int joined = -1;    // the last start that has joined the deque
        for (int i = 1; i <= n; i++) {
            int last = i - 1; // the piece's last character
            if (last >= 1 && s[last - 1] == s[last]) latest = last - 1;
            while (joined < latest) {
                joined++;
                // The back needs as many pieces or more, and goes out of reach sooner.
                while (!waiting.empty() && best[waiting.back()] >= best[joined]) waiting.pop_back();
                waiting.push_back(joined);
            }
            int earliest = max(0, i - frame); // any earlier start makes the piece too long
            while (!waiting.empty() && waiting.front() < earliest) waiting.pop_front();
            if (!waiting.empty()) {
                int source = waiting.front(); // the front needs the fewest pieces
                best[i] = best[source] + 1;
            }
        }
        return best[n] >= INF ? -1 : best[n];
    }
};
