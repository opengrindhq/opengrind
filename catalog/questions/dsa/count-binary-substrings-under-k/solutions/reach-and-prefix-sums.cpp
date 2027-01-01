#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> countKConstraintSubstrings(string s, int k, vector<vector<int>>& queries) {
        int n = s.size();
        // reach[i]: the furthest end where s[i..reach[i]] has at most k zeros or at most k ones.
        vector<int> reach(n, 0);
        int zeros = 0, ones = 0, end = -1;
        for (int start = 0; start < n; start++) {
            while (end + 1 < n) {
                int nz = zeros + (s[end + 1] == '0');
                int no = ones + (s[end + 1] == '1');
                if (min(nz, no) > k) break;
                zeros = nz;
                ones = no;
                end++;
            }
            reach[start] = end;
            if (s[start] == '0') zeros--;
            else ones--;
        }

        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) {
            int count = reach[i] - i + 1;
            prefix[i + 1] = prefix[i] + count;
        }

        vector<long long> answers;
        for (const auto& query : queries) {
            int left = query[0], right = query[1];
            int firstFull = max(left, (int)(lower_bound(reach.begin(), reach.end(), right) - reach.begin()));
            long long m = right - firstFull + 1;
            long long before = prefix[firstFull] - prefix[left];
            long long full = m * (m + 1) / 2;
            long long answer = before + full;
            answers.push_back(answer);
        }
        return answers;
    }
};
