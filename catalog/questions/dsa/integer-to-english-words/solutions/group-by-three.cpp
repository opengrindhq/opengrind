#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string numberToWords(int num) {
        if (num == 0) return "Zero";
        static const long long values[] = {1000000000LL, 1000000LL, 1000LL};
        static const char* scales[] = {"Billion", "Million", "Thousand"};
        vector<string> words;
        long long rest = num;
        for (int i = 0; i < 3; i++) {
            long long group = rest / values[i];
            if (group > 0) {
                addBelowThousand((int)group, words);
                words.push_back(scales[i]);
            }
            rest %= values[i];
        }
        if (rest > 0) addBelowThousand((int)rest, words);
        string out;
        for (size_t i = 0; i < words.size(); i++) {
            if (i > 0) out += " ";
            out += words[i];
        }
        return out;
    }

private:
    void addBelowThousand(int n, vector<string>& words) {
        static const char* ones[] = {"", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine"};
        static const char* teens[] = {"Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen",
                                      "Sixteen", "Seventeen", "Eighteen", "Nineteen"};
        static const char* tens[] = {"", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety"};
        if (n >= 100) {
            words.push_back(ones[n / 100]);
            words.push_back("Hundred");
        }
        int rest = n % 100;
        if (rest >= 20) {
            words.push_back(tens[rest / 10]);
            if (rest % 10) words.push_back(ones[rest % 10]);
        } else if (rest >= 10) {
            words.push_back(teens[rest - 10]);
        } else if (rest > 0) {
            words.push_back(ones[rest]);
        }
    }
};
