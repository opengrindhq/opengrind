#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countConfusingNumbers(int n) {
        string digits = to_string(n);
        int length = digits.size();
        long long power[12];
        power[0] = 1;
        for (int i = 1; i < 12; i++) power[i] = power[i - 1] * 5;

        // Every number from 1 to n whose digits are all turnable.
        // Shorter numbers: the first digit is 1, 6, 8 or 9, and each later digit is any of the five.
        long long shorter = 0;
        for (int size = 1; size < length; size++) shorter += 4 * power[size - 1];
        long long turnable = shorter;
        const int valid[5] = {0, 1, 6, 8, 9};
        bool allTurnable = true;
        for (int i = 0; i < length; i++) {
            int d = digits[i] - '0';
            int smaller = 0;
            for (int x : valid) {
                if (x < d && !(i == 0 && x == 0)) smaller++;
            }
            long long free = power[length - i - 1];
            long long block = smaller * free;
            turnable += block;
            if (!isTurnable(d)) {
                allTurnable = false;
                break;
            }
        }
        if (allTurnable) turnable++;

        // Turnable numbers that turn into themselves are not confusing.
        long long same = 0;
        for (int size = 1; size <= length; size++) {
            for (const string& text : mirrored(size)) {
                bool inRange = text[0] != '0' && stoll(text) <= n;
                if (inRange) same++;
            }
        }
        return (int)(turnable - same);
    }

private:
    static bool isTurnable(int d) {
        return d == 0 || d == 1 || d == 6 || d == 8 || d == 9;
    }

    static char turn(char c) {
        if (c == '6') return '9';
        if (c == '9') return '6';
        return c;
    }

    // Every text of this many digits that turns into itself. The first digit fixes the last one.
    vector<string> mirrored(int size) {
        if (size == 0) return {""};
        if (size == 1) return {"0", "1", "8"};
        vector<string> inner = mirrored(size - 2);
        const char outer[5] = {'0', '1', '6', '8', '9'};
        vector<string> out;
        for (char a : outer) {
            for (const string& middle : inner) {
                out.push_back(string(1, a) + middle + string(1, turn(a)));
            }
        }
        return out;
    }
};
