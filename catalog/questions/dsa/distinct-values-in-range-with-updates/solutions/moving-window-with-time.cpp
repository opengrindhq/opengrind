#include <algorithm>
#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> distinctInRanges(vector<int>& nums, vector<vector<int>>& ops) {
        struct Query { int leftBlock, rightBlock, t, l, r, idx; };
        vector<int> updPos, updVal;
        vector<Query> queries;
        int block = max(1, (int)round(pow((double)nums.size(), 2.0 / 3.0)));
        int largest = *max_element(nums.begin(), nums.end());
        for (auto& op : ops) {
            if (op[0] == 1) {
                int i = op[1], j = op[2];
                queries.push_back({(i - 1) / block, (j - 1) / block, (int)updPos.size(), i, j, (int)queries.size()});
            } else {
                updPos.push_back(op[1]);
                updVal.push_back(op[2]);
                largest = max(largest, op[2]);
            }
        }
        vector<int> arr(1, 0);  // positions start at 1, so slot 0 is unused
        arr.insert(arr.end(), nums.begin(), nums.end());
        sort(queries.begin(), queries.end(), [](const Query& a, const Query& b) {
            if (a.leftBlock != b.leftBlock) return a.leftBlock < b.leftBlock;
            if (a.rightBlock != b.rightBlock) return a.rightBlock < b.rightBlock;
            return a.t < b.t;
        });
        vector<int> freq(largest + 1, 0);
        int distinct = 0;
        vector<int> answers(queries.size(), 0);
        int left = 1, right = 0, done = 0;
        for (const Query& q : queries) {
            int l = q.l, r = q.r, t = q.t;
            while (done != t) {
                bool forward = done < t;
                int k = forward ? done : done - 1;
                int p = updPos[k];
                int newVal = updVal[k];
                int old = arr[p];
                arr[p] = newVal;
                updVal[k] = old;
                if (left <= p && p <= right) {
                    if (freq[old] == 1) distinct--;
                    freq[old]--;
                    if (freq[newVal] == 0) distinct++;
                    freq[newVal]++;
                }
                done = forward ? k + 1 : k;
            }
            while (right < r) {
                int x = arr[right + 1];
                if (freq[x] == 0) distinct++;
                freq[x]++;
                right++;
            }
            while (left > l) {
                int x = arr[left - 1];
                if (freq[x] == 0) distinct++;
                freq[x]++;
                left--;
            }
            while (right > r) {
                int x = arr[right];
                if (freq[x] == 1) distinct--;
                freq[x]--;
                right--;
            }
            while (left < l) {
                int x = arr[left];
                if (freq[x] == 1) distinct--;
                freq[x]--;
                left++;
            }
            answers[q.idx] = distinct;
        }
        return answers;
    }
};
