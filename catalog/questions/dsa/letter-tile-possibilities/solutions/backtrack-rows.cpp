#include <map>
#include <string>
using namespace std;

class Solution {
public:
    int numTilePossibilities(string tiles) {
        map<char, int> left;
        for (char letter : tiles) left[letter]++;
        return extend(left, "");
    }

private:
    // Count every row that starts with this prefix and is longer than it.
    int extend(map<char, int>& left, const string& prefix) {
        int total = 0;
        for (auto& entry : left) {  // each letter once, however many tiles of it are left
            if (entry.second > 0) {
                char letter = entry.first;
                string row = prefix + letter;
                entry.second--;
                total += 1 + extend(left, row);
                entry.second++;  // put the tile back
            }
        }
        return total;
    }
};
