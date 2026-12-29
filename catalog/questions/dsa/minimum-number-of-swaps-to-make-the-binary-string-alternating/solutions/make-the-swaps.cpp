#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minSwaps(string s) {
        int n = s.size();
        int ones = count(s.begin(), s.end(), '1');
        int best = -1;
        for (char first : string("01")) {
            // The alternating string of this length that starts with `first`.
            char other = (first == '0') ? '1' : '0';
            string target(n, first);
            for (int i = 1; i < n; i += 2) target[i] = other;
            // A swap never changes how many ones there are, so this form is out of reach.
            if (count(target.begin(), target.end(), '1') != ones) continue;
            string row = s;
            vector<int> onesToMove, zerosToMove;
            for (int i = 0; i < n; i++) {
                if (row[i] == '1' && target[i] == '0') onesToMove.push_back(i);
                if (row[i] == '0' && target[i] == '1') zerosToMove.push_back(i);
            }
            int swaps = 0;
            // Both lists have the same length, because the form has as many ones as s.
            while (!onesToMove.empty()) {
                int i = onesToMove.back();
                onesToMove.pop_back();
                int j = zerosToMove.back();
                zerosToMove.pop_back();
                swap(row[i], row[j]);
                swaps++;
            }
            if (best < 0 || swaps < best) best = swaps;
        }
        return best;
    }
};
