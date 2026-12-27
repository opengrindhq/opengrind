#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> rangeMin(vector<int>& finish_times, vector<vector<int>>& queries) {
        int n = finish_times.size();
        // table[k][i] is the smallest of the 2^k values from index i
        vector<vector<int>> table;
        table.push_back(finish_times);
        for (int size = 2; size <= n; size *= 2) {
            int half = size / 2;
            const vector<int>& prev = table.back();
            vector<int> row(n - size + 1);
            for (int i = 0; i + size <= n; i++) {
                int first = prev[i];          // the block's first half
                int second = prev[i + half];  // its second half
                row[i] = min(first, second);
            }
            table.push_back(row);
        }
        vector<int> answers;
        for (auto& query : queries) {
            int left = query[0], right = query[1];
            int length = right - left + 1;
            int k = 31 - __builtin_clz(length);
            int size = 1 << k;             // the largest power of two that fits
            int start = right - size + 1;  // the second block ends at right
            int front = table[k][left];
            int back = table[k][start];
            answers.push_back(min(front, back));
        }
        return answers;
    }
};
