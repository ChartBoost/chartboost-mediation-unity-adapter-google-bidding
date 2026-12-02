using System;
using System.Collections.Generic;
using Chartboost.Mediation.GoogleBidding;
using Chartboost.Testing;
using NUnit.Framework;

namespace Chartboost.Tests
{
    internal class GoogleBiddingAdapterTests
    {
        [Test]
        public void Identity() => AdapterContract.AssertIdentity("google_googlebidding", "Google Bidding", GoogleBiddingAdapter.AdapterUnityVersion,
            GoogleBiddingAdapter.PartnerIdentifier, GoogleBiddingAdapter.PartnerDisplayName, GoogleBiddingAdapter.AdapterNativeVersion, GoogleBiddingAdapter.PartnerSDKVersion);

        [Test]
        public void TestDeviceIdsKeepsItsValue()
            => AdapterContract.AssertKeeps(() => GoogleBiddingAdapter.TestDeviceIds, value => GoogleBiddingAdapter.TestDeviceIds = value,
                new List<string> { "33BE2250B43518CCDA7DE426D04EE231", "33BE2250B43518CCDA7DE426D04EE232" }, Array.Empty<string>());

        [Test]
        public void TestDeviceIdsReadsEmptyAfterNull()
            => AdapterContract.AssertNullReadsEmpty(() => GoogleBiddingAdapter.TestDeviceIds, value => GoogleBiddingAdapter.TestDeviceIds = value);
    }
}
