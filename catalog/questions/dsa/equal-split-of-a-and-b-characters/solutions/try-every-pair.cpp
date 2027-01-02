#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> equalSplitCuts(string text) {
        int n = text.size();
        int totalA = count(text.begin(), text.end(), 'a');
        int halfA = totalA / 2;
        int halfB = (n - totalA) / 2;
        for (int i = 0; i <= n; i++) {
            for (int j = i + 1; j <= n; j++) {
                string piece = text.substr(i, j - i);
                int a = count(piece.begin(), piece.end(), 'a');
                int b = (int)piece.size() - a;
                if (a == halfA && b == halfB) return {i, j};
            }
        }
        return {};
    }
};
