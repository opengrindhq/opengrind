#include <algorithm>
#include <cstdint>
#include <utility>
#include <vector>
using namespace std;

// An integer of any length: a sign and its base-2^32 digits, lowest first. Zero has no digits.
struct Big {
    bool negative = false;
    vector<uint32_t> digits;

    Big(long long value = 0) : negative(value < 0) {
        for (unsigned long long rest = value < 0 ? -value : value; rest > 0; rest >>= 32)
            digits.push_back((uint32_t)rest);
    }

    bool isZero() const { return digits.empty(); }

    void trim() {
        while (!digits.empty() && digits.back() == 0) digits.pop_back();
        if (digits.empty()) negative = false;
    }

    Big operator*(const Big& other) const {
        Big out;
        out.negative = negative != other.negative;
        out.digits.assign(digits.size() + other.digits.size(), 0);
        for (size_t i = 0; i < digits.size(); i++) {
            uint64_t carry = 0;
            for (size_t j = 0; j < other.digits.size(); j++) {
                carry += (uint64_t)digits[i] * other.digits[j] + out.digits[i + j];
                out.digits[i + j] = (uint32_t)carry;
                carry >>= 32;
            }
            out.digits[i + other.digits.size()] = (uint32_t)carry;
        }
        out.trim();
        return out;
    }

    Big operator-(const Big& other) const {
        Big out;
        if (negative != other.negative) { // the signs differ, so the sizes add up
            out.negative = negative;
            uint64_t carry = 0;
            for (size_t i = 0; i < max(digits.size(), other.digits.size()) || carry > 0; i++) {
                carry += (uint64_t)at(i) + other.at(i);
                out.digits.push_back((uint32_t)carry);
                carry >>= 32;
            }
        } else { // the same sign, so take the smaller size from the larger
            bool flipped = smallerThan(other);
            const Big& large = flipped ? other : *this;
            const Big& small = flipped ? *this : other;
            out.negative = negative != flipped;
            int64_t borrow = 0;
            for (size_t i = 0; i < large.digits.size(); i++) {
                int64_t digit = (int64_t)large.at(i) - small.at(i) - borrow;
                borrow = digit < 0 ? 1 : 0;
                out.digits.push_back((uint32_t)(digit + (borrow << 32)));
            }
        }
        out.trim();
        return out;
    }

private:
    uint32_t at(size_t i) const { return i < digits.size() ? digits[i] : 0; }

    bool smallerThan(const Big& other) const { // by size, signs left out
        if (digits.size() != other.digits.size()) return digits.size() < other.digits.size();
        return lexicographical_compare(digits.rbegin(), digits.rend(), other.digits.rbegin(), other.digits.rend());
    }
};

class Solution {
public:
    int matrixRank(vector<vector<int>>& matrix) {
        int n = matrix.size(), m = matrix[0].size();
        vector<vector<Big>> rows(n);
        for (int r = 0; r < n; r++)
            for (int x : matrix[r]) rows[r].push_back(Big(x));
        int rank = 0;
        for (int col = 0; col < m; col++) {
            // The first row not used yet with a nonzero entry in this column, or n when there is none.
            int pivot = rank;
            while (pivot < n && rows[pivot][col].isZero()) pivot++;
            if (pivot == n) continue;
            swap(rows[rank], rows[pivot]);
            const vector<Big>& top = rows[rank];
            const Big& head = top[col];
            rank++;
            for (int r = rank; r < n; r++) {
                const Big lead = rows[r][col];
                if (lead.isZero()) continue;
                // Both products hold head * lead in this column, so the entry becomes 0. No fractions are needed.
                for (int c = 0; c < m; c++) rows[r][c] = head * rows[r][c] - lead * top[c];
            }
        }
        return rank;
    }
};
