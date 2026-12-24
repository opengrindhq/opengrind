#include <string>
#include <vector>
using namespace std;

class Solution {
    int findShift(const string& source, const string& target) {
        if (source.size() != target.size()) return -1;
        for (int shift = 0; shift < 26; shift++) {
            bool matches = true;
            for (size_t i = 0; i < source.size() && matches; i++) {
                matches = (source[i] - 'a' + shift) % 26 == target[i] - 'a';
            }
            if (matches) return shift;
        }
        return -1;  // no shift turns source into target
    }

public:
    vector<vector<string>> groupShifted(vector<string>& strings) {
        vector<vector<string>> groups;
        for (const string& word : strings) {
            bool placed = false;
            for (auto& group : groups) {
                int shift = findShift(group[0], word);
                if (shift >= 0) {
                    group.push_back(word);
                    placed = true;
                    break;
                }
            }
            if (!placed) groups.push_back({word});
        }
        return groups;
    }
};
