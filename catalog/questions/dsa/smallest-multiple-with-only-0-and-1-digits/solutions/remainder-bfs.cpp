#include <algorithm>
#include <queue>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string smallestBinaryMultiple(int n) {
        int start = 1 % n;
        vector<int> parent(n, -1);
        vector<char> digit(n, '0');
        vector<bool> seen(n, false);
        queue<int> q;
        seen[start] = true;
        digit[start] = '1';
        q.push(start);
        while (!seen[0]) {
            int r = q.front();
            q.pop();
            for (int d = 0; d <= 1; d++) {
                int value = 10 * r + d;
                int nr = value % n;
                if (!seen[nr]) {
                    seen[nr] = true;
                    parent[nr] = r;
                    digit[nr] = (char)('0' + d);
                    q.push(nr);
                }
            }
        }
        string out;
        for (int r = 0; r != -1; r = parent[r]) {
            out += digit[r];
        }
        reverse(out.begin(), out.end());
        return out;
    }
};
