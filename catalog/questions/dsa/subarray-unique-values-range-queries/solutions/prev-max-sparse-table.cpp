#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> allUniqueInRanges(vector<int>& nums, vector<vector<int>>& queries) {
        int n = nums.size();
        unordered_map<int, int> last;  // value -> the index it was last seen at
        vector<int> prev;              // prev[i] is the link of i: where nums[i] last appeared before i, or -1
        for (int i = 0; i < n; i++) {
            auto found = last.find(nums[i]);
            int link = found == last.end() ? -1 : found->second;
            prev.push_back(link);
            last[nums[i]] = i;
        }
        vector<vector<int>> table = {prev};  // table[k][i] is the largest link among the 2^k positions from i
        for (int size = 2; size <= n; size *= 2) {
            int half = size / 2;
            const vector<int>& below = table.back();
            vector<int> row;
            for (int start = 0; start + size <= n; start++) {
                int first = below[start];          // the block's first half
                int second = below[start + half];  // its second half
                row.push_back(max(first, second));
            }
            table.push_back(row);
        }
        vector<bool> answers;
        for (auto& query : queries) {
            int l = query[0], r = query[1];
            int length = r - l + 1;
            int k = 0;
            while ((1 << (k + 1)) <= length) k++;
            int span = 1 << k;        // the largest power of two that fits
            int tail = r - span + 1;  // the second block ends at r
            int front = table[k][l];
            int back = table[k][tail];
            int top = max(front, back);
            answers.push_back(top < l);  // every link leaves the range
        }
        return answers;
    }
};
