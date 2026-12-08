#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string multiply(string num1, string num2) {
        int n = num1.size();
        int m = num2.size();
        vector<int> cells(n + m, 0);
        for (int i = n - 1; i >= 0; i--) {
            for (int j = m - 1; j >= 0; j--) {
                cells[i + j + 1] += (num1[i] - '0') * (num2[j] - '0');
            }
        }
        for (int k = n + m - 1; k > 0; k--) {
            cells[k - 1] += cells[k] / 10;
            cells[k] %= 10;
        }
        int start = 0;
        while (start < n + m - 1 && cells[start] == 0) {
            start++;
        }
        string result;
        for (int k = start; k < n + m; k++) {
            result += char('0' + cells[k]);
        }
        return result;
    }
};
