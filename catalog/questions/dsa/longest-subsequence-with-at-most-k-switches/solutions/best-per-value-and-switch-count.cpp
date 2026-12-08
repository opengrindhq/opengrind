#include <algorithm>
#include <array>
#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSubsequence(vector<int>& nums, int k) {
        // best[value][j]: the longest subsequence so far that ends with this value and uses at most j switches.
        unordered_map<int, vector<int>> best;
        // For each switch count j: the two best (length, value) entries under two different values.
        array<pair<int, int>, 2> empty = {make_pair(0, -1), make_pair(0, -1)};
        vector<array<pair<int, int>, 2>> top(k + 1, empty);
        int answer = 0;
        for (int x : nums) {
            vector<int>& row = best.try_emplace(x, k + 1, 0).first->second;
            vector<int> extended(k + 1);
            for (int j = 0; j <= k; j++) {
                int length = row[j] + 1;
                if (j > 0) {
                    const auto& entry = top[j - 1];
                    pair<int, int> other = entry[0].second == x ? entry[1] : entry[0];
                    length = max(length, other.first + 1);
                }
                extended[j] = length;
            }
            for (int j = 0; j <= k; j++) {
                if (extended[j] > row[j]) {
                    row[j] = extended[j];
                    insertTop(top[j], extended[j], x);
                }
            }
            answer = max(answer, extended[k]);
        }
        return answer;
    }

private:
    static void insertTop(array<pair<int, int>, 2>& entry, int length, int value) {
        if (entry[0].second == value) {
            entry[0].first = length;
        } else if (entry[1].second == value) {
            if (length > entry[0].first) {
                entry[1] = entry[0];
                entry[0] = {length, value};
            } else {
                entry[1] = {length, value};
            }
        } else if (length > entry[0].first) {
            entry[1] = entry[0];
            entry[0] = {length, value};
        } else if (length > entry[1].first) {
            entry[1] = {length, value};
        }
    }
};
