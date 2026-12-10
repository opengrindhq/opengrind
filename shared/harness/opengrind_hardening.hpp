// Makes a failed libc++ hardening check print its message. opengrind_runtime.hpp includes it
// before any standard header, so it is in effect in every C++ compilation.
//
// Solutions are built with _LIBCPP_HARDENING_MODE_EXTENSIVE, whose failed checks trap
// (SIGTRAP) with no message. DEBUG mode aborts with one, but it also checks the whole
// red-black tree on every std::map or std::set erase, which makes a correct solution too
// slow. So: EXTENSIVE's checks, with the trap replaced by the verbose abort DEBUG uses. A
// failed check prints "libc++ Hardening assertion <cond> failed: <message>" and aborts, and
// the runner reads that (Diagnostics.swift).
//
// _LIBCPP___VERBOSE_TRAP is the include guard of libc++'s <__verbose_trap> and
// _LIBCPP_VERBOSE_TRAP the macro it defines. Both are libc++ internals: if they change, a
// failed check is a bare trap again, and the runner's tests say so.
#pragma once
#include <__config>
#if _LIBCPP_VERSION < 190000
// libc++ 18 (e.g. Ubuntu 24.04) defines _LIBCPP_ASSERTION_HANDLER directly in <__assertion_handler>
// without <__verbose_trap>; prepend "libc++ Hardening assertion " so Diagnostics parses it identically.
#  define _LIBCPP___ASSERTION_HANDLER
#  include <__verbose_abort>
#  define _LIBCPP_ASSERTION_HANDLER(message) _LIBCPP_VERBOSE_ABORT("libc++ Hardening assertion %s", message)
#else
#  define _LIBCPP___VERBOSE_TRAP
#  include <__verbose_abort>
#  define _LIBCPP_VERBOSE_TRAP(message) _LIBCPP_VERBOSE_ABORT("%s", message)
#endif
