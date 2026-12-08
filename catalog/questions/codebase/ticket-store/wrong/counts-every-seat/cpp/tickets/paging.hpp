// Splitting a list of results into the pages the shop shows.
#pragma once

#include <algorithm>
#include <utility>
#include <vector>

namespace paging {

// The first and last positions, counting from 0, on page `page` of `size` results. Pages count from 1.
inline std::pair<long long, long long> pageBounds(int page, int size) {
    long long first = static_cast<long long>(page - 1) * size;
    long long last = first + size - 1;
    return {first, last};
}

// The items on one page. A page past the end, or a page or size below 1, is empty.
template <typename T>
std::vector<T> pageOf(const std::vector<T>& items, int page, int size) {
    if (page < 1 || size < 1) return {};
    auto bounds = pageBounds(page, size);
    long long count = static_cast<long long>(items.size());
    long long first = std::min(bounds.first, count);
    long long last = std::min(bounds.second + 1, count);
    return std::vector<T>(items.begin() + first, items.begin() + last);
}

}  // namespace paging
