#include <string>
#include <vector>
using namespace std;

class Solution {
    void addPairs(const string& num1, const string& num2, vector<int>& totals) {
        int n = num1.size();
        int m = num2.size();
        for (int i = n - 1; i >= 0; i--) {
            for (int j = m - 1; j >= 0; j--) {
                int a = num1[i] - '0';
                int b = num2[j] - '0';
                int product = a * b;
                // The last digits, i = n - 1 and j = m - 1, land in the last column, n + m - 1.
                int column = i + j + 1;
                totals[column] += product;
            }
        }
    }

public:
    string multiply(string num1, string num2) {
        int size = num1.size() + num2.size();
        vector<int> columns(size, 0);
        addPairs(num1, num2, columns);
        // Sweep right to left, carrying the tens of each column into the column on its left.
        for (int k = size - 1; k > 0; k--) {
            int total = columns[k];
            int carry = total / 10;
            columns[k] = total % 10;
            int left = k - 1;
            columns[left] += carry;
        }
        int start = 0;
        while (start < size - 1 && columns[start] == 0) {
            start++;
        }
        string digits;
        for (int k = start; k < size; k++) {
            digits += char('0' + columns[k]);
        }
        return digits;
    }
};
