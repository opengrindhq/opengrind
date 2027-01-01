#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> countKConstraintSubstrings(string s, int k, vector<vector<int>>& queries) {
        vector<long long> answers;
        for (const auto& query : queries) {
            int left = query[0], right = query[1];
            int zeros = 0, ones = 0;
            int end = left - 1;
            long long total = 0;
            for (int start = left; start <= right; start++) {
                while (end + 1 <= right) {
                    int nz = zeros + (s[end + 1] == '0');
                    int no = ones + (s[end + 1] == '1');
                    if (min(nz, no) > k) break;
                    zeros = nz;
                    ones = no;
                    end++;
                }
                int count = end - start + 1;
                total += count;
                if (s[start] == '0') zeros--;
                else ones--;
            }
            answers.push_back(total);
        }
        return answers;
    }
};
