#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int numTilePossibilities(string tiles) {
        unordered_set<string> rows;
        for (int k = 1; k <= (int)tiles.size(); k++) {
            vector<string> arrangements;
            vector<bool> used(tiles.size(), false);
            arrange(tiles, k, used, "", arrangements);
            rows.insert(arrangements.begin(), arrangements.end());  // the set drops the repeats
        }
        return (int)rows.size();
    }

private:
    // Every order of every k tiles, with equal letters still counted as separate tiles.
    void arrange(const string& tiles, int k, vector<bool>& used, const string& picked, vector<string>& arrangements) {
        if ((int)picked.size() == k) {
            arrangements.push_back(picked);
            return;
        }
        for (size_t i = 0; i < tiles.size(); i++) {
            if (used[i]) continue;
            used[i] = true;
            arrange(tiles, k, used, picked + tiles[i], arrangements);
            used[i] = false;
        }
    }
};
